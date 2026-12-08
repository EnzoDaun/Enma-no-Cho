using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Runtime
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour, IDamageable
    {
        // Sem este evento o GameFlow não sabe da morte, que só tocaria a animação.
        public event Action Died;
        // O HUD pisca as cargas de Ki quando o shuriken é recusado por falta de carga.
        public event Action KiRefused;
        public int CurrentHealth => health.Current;
        public int MaxHealth => health.Max;
        // O HUD mostra os onigiris embaixo dos corações (design, seção 4).
        public int Onigiris => provisions.Count;
        public int MaxOnigiris => provisions.Max;
        // O HUD mostra as cargas de Ki ao lado dos onigiris (design, seção 4).
        public int Ki => ki.Charges;
        public int MaxKi => ki.Max;
        // O HUD mostra as moedas; a Coin soma aqui ao ser tocada.
        public Wallet Wallet { get; } = new Wallet();
        public WeaponStats Weapon => weapon;
        // O nível de cada arma no ferreiro: a katana largada volta com o dela.
        public ForgeLevels<WeaponStats> Forge { get; private set; }
        // As notas de uma arma com o nível dela: a da mão e a do chão se comparam cada uma com o seu.
        public WeaponScores ScoresOf(WeaponStats other) => other.ScoresFor(Forge.Damage(other, other.damage));
        public float InteractRange => stats.interactRange;
        // A Força e a Velocidade valem a cada golpe e a cada passo; a Vida e o Ki mudam pelos três métodos abaixo.
        public Attributes Attributes { get; private set; }
        // Os dois espaços de equipável (design, seção 4); o HUD mostra o que está em cada um.
        public EquipmentSlots<ItemStats> Equipment { get; } = new EquipmentSlots<ItemStats>(2);

        [SerializeField] PlayerStats stats;
        // A katana: toda partida e todo renascimento começam com ela (design, seção 3).
        [SerializeField] WeaponStats weapon;
        [SerializeField] InputActionAsset actions;
        [SerializeField] SlashArc slash;
        // A arma na mão enquanto o golpe dura (design, seção 4); some fora dele.
        [SerializeField] SpriteRenderer weaponInHand;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer body;
        [SerializeField] float blinkInterval = 0.1f;
        [SerializeField] HitFeedback feedback;
        [SerializeField] TrailRenderer dashTrail;
        [Header("Comer (design, seções 4 e 5)")]
        [SerializeField] SpriteRenderer eatEffect;
        [SerializeField] Sprite[] eatEffectFrames;
        [SerializeField] float eatEffectFrameTime = 0.1f;
        [SerializeField] AudioSource sfx;
        [SerializeField] AudioClip eatSound;
        [Header("Poder: shuriken (design, seção 4)")]
        [SerializeField] Sprite[] shurikenFrames;
        [SerializeField] AudioClip shurikenSound;
        [Header("Poderes do mestre: Raiton e Fūton (design, seção 4)")]
        // O círculo e o raio do Raijin, na camada Enemy; cada Raiton é uma cópia, para dois seguidos não dividirem o círculo.
        [SerializeField] CircleStrike raitonStrike;
        // O redemoinho do Fujin nos pés do ninja.
        [SerializeField] Sprite[] futonFrames;
        [SerializeField] float futonFrameTime = 0.06f;

        Rigidbody2D rb;
        Camera cam;
        InputActionMap map;
        InputAction move, aim, attack, dash, heal, interact, power, dodge;

        Health health;
        Provisions provisions;
        KiMeter ki;
        int enemyMask, playerMask;
        readonly Collider2D[] futonHits = new Collider2D[16];
        readonly System.Collections.Generic.List<EnemyBrain> pushed = new System.Collections.Generic.List<EnemyBrain>();
        float eatEndsAt = float.NegativeInfinity;
        float eatStartedAt;
        bool eating;
        ComboCounter combo;
        Cooldown attackCooldown, dashCooldown;
        readonly Facing facing = new Facing();

        Vector2 dashDirection;
        float dashEndsAt = float.NegativeInfinity;
        float hurtEndsAt = float.NegativeInfinity;
        // A pose de ataque dura até o próximo golpe ser possível; enquanto isso o ninja olha para a mira.
        float attackEndsAt = float.NegativeInfinity;
        // O passo à frente da estocada: a física move o corpo, e a parede segura como em qualquer passo.
        float stepEndsAt = float.NegativeInfinity;
        // O empurrão sem dano (a explosão da virada do Oni): a física move o corpo, e a parede segura.
        float shoveEndsAt = float.NegativeInfinity;
        Vector2 shoveVelocity;
        // O vento da rajada do Fujin (design, seção 6): soma ao andar e ao dash, em vez de tomar o lugar deles como o
        // empurrão; sem isso o ninja não sairia da faixa pelo lado nem a atravessaria com o dash. Vale um passo da física.
        Vector2 windVelocity;
        Vector2 stepVelocity;
        Vector2 attackDirection;
        float hideAt = float.PositiveInfinity;
        string playingState;

        bool IsDashing => Time.time < dashEndsAt;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            cam = Camera.main;

            map = actions.FindActionMap("Player", true);
            move = map.FindAction("Move", true);
            aim = map.FindAction("Aim", true);
            attack = map.FindAction("Attack", true);
            dash = map.FindAction("Dash", true);
            heal = map.FindAction("Heal", true);
            interact = map.FindAction("Interact", true);
            power = map.FindAction("Power", true);
            dodge = map.FindAction("Dodge", true);

            Attributes = new Attributes(stats.maxHealth, stats.kiCharges, stats.strength, stats.speed);
            health = new Health(Attributes.Health, stats.hurtInvulnerability);
            // Renascer recarrega a cena e cria a conta cheia de novo.
            provisions = new Provisions(stats.onigiriCount, stats.onigiriHeal);
            ki = new KiMeter(Attributes.Ki, stats.kiHitsPerCharge);
            enemyMask = LayerMask.GetMask("Enemy");
            playerMask = LayerMask.GetMask("Player");
            if (eatEffect != null)
                eatEffect.enabled = false;
            health.Died += () => Died?.Invoke();
            Forge = new ForgeLevels<WeaponStats>(stats.forgeCost, stats.forgeDamagePerLevel, stats.forgeMaxLevel);
            Equip(weapon);
            dashCooldown = new Cooldown(stats.dashCooldown);
        }

        void OnEnable() => map.Enable();
        // Desligado, o FixedUpdate para e o corpo guarda a última velocidade: na conversa com um NPC o ninja
        // deslizava até a parede (1,24 unidade). E o Update para: sem o parado, ele
        // falaria andando no lugar. Morto, fica a animação de morte.
        void OnDisable()
        {
            map.Disable();
            if (rb != null)
                rb.linearVelocity = Vector2.zero;
            if (animator != null && animator.isActiveAndEnabled && health != null && !health.IsDead)
                Play(CharacterAnimation.State(CharacterAction.Idle, facing.Current));
        }

        void Update()
        {
            if (health.IsDead)
            {
                // Some junto com a fumaça; o GameFlow abre o Game Over pela duração do clipe de morte.
                if (Time.time >= hideAt)
                    body.enabled = false;
                return;
            }

            float now = Time.time;
            var input = move.ReadValue<Vector2>();
            var aimDirection = AimDirection();

            body.enabled = now >= hurtEndsAt || Mathf.Repeat(now, blinkInterval * 2f) < blinkInterval;

            if (eating)
            {
                // O dash interrompe a comida sem gastar o onigiri e sai normalmente logo abaixo.
                if (dash.WasPressedThisFrame())
                    StopEating();
                else
                {
                    if (now >= eatEndsAt)
                        FinishEating();
                    else
                        AnimateEatEffect(now);
                    // Parado: sem andar e sem atacar enquanto come.
                    Play(CharacterAnimation.State(CharacterAction.Idle, facing.Update(0f, 0f, aimDirection.x, aimDirection.y, false)));
                    return;
                }
            }
            else if (heal.WasPressedThisFrame() && !IsDashing && provisions.CanEat(health.Current, health.Max))
            {
                StartEating(now);
                return;
            }

            // O mais perto dentro do alcance ganha o ícone do E; comendo, o ícone não aparece.
            var target = Interactable.Focus(transform.position, stats.interactRange);
            if (target != null && interact.WasPressedThisFrame() && !IsDashing)
            {
                target.Interact(this);
                // A conversa com o NPC desliga o ninja: o resto do quadro tocaria o andar por cima do parado do OnDisable.
                if (!enabled)
                    return;
            }

            if (dash.WasPressedThisFrame() && !IsDashing && dashCooldown.TryUse(now))
            {
                // Parado, o dash vai para a mira.
                dashDirection = input != Vector2.zero ? input.normalized : aimDirection;
                dashEndsAt = now + stats.dashDuration;
                PlaySound(Sfx.Dash);
            }
            else if (attack.WasPressedThisFrame() && !IsDashing && attackCooldown.TryUse(now))
            {
                int step = combo.Advance(now);
                bool finisher = step == weapon.comboSteps;
                bool own = finisher && weapon.ownFinisher;
                // O giro da lança e a foice da kusarigama não seguem a regra do 1,5 vez maior: têm alcance e empurrão
                // próprios (design, seção 5).
                float scale = finisher && !own ? stats.finisherScale : 1f;
                attackDirection = SnapTo8(aimDirection);
                var strike = own ? OwnFinisherStrike() : new Strike
                {
                    Reach = weapon.slashRadius,
                    Angle = weapon.slashAngle,
                    StripWidth = weapon.strip ? weapon.stripWidth : 0f,
                    // A Força soma a cada golpe de arma; o shuriken é poder de Ki e não soma (design, seção 4).
                    Damage = Forge.Damage(weapon, weapon.damage) + Attributes.Strength,
                    // O golpe final empurra mais, como sai maior.
                    Knockback = weapon.knockback * scale,
                    Frames = finisher && weapon.finisherFrames.Length > 0 ? weapon.finisherFrames : weapon.effectFrames,
                    EffectAngle = weapon.effectAngle,
                    EffectForward = weapon.effectForward,
                    EffectScale = weapon.effectScale,
                    Chain = weapon.chain,
                };
                // Os cortes em arco alternam o lado a cada passo, para o combo ser legível (design, seção 4).
                int hits = slash.Swing(attackDirection, strike, weapon.alternateSides && step % 2 == 0, scale);
                attackEndsAt = now + weapon.attackCooldown;
                // O último golpe próprio é parado, sem o passo da estocada.
                if (weapon.stepForward > 0f && !own)
                {
                    stepVelocity = attackDirection * (weapon.stepForward / stats.stepDuration);
                    stepEndsAt = now + stats.stepDuration;
                }
                if (feedback != null)
                    feedback.PlayClip(weapon.swingSound);
                // Cada inimigo acertado conta para o Ki, como no design: "cada 3 acertos de espada".
                for (int i = 0; i < hits; i++)
                    ki.RegisterHit();
                if (hits > 0 && feedback != null)
                {
                    feedback.Impact(stats.hitstopDuration, stats.shakeDuration, stats.shakeStrength);
                    feedback.Play(Sfx.Hit);
                }
            }

            else if (power.WasPressedThisFrame() && !IsDashing)
            {
                if (RunProgress.Powers.Attack == AttackPower.Raiton)
                    CastRaiton();
                else
                    ThrowShuriken(aimDirection);
            }
            // Antes de o mestre ensinar, o espaço da esquiva está vazio e o Shift não faz nada (design, seção 4).
            else if (dodge.WasPressedThisFrame() && !IsDashing && RunProgress.Powers.FutonKnown)
                CastFuton();

            if (dashTrail != null)
                dashTrail.emitting = IsDashing;

            bool attacking = now < attackEndsAt;
            ShowWeaponInHand(attacking);
            var direction = facing.Update(input.x, input.y, aimDirection.x, aimDirection.y, attacking);
            var action = IsDashing ? CharacterAction.Jump
                : attacking ? CharacterAction.Attack
                : input != Vector2.zero ? CharacterAction.Walk
                : CharacterAction.Idle;
            Play(CharacterAnimation.State(action, direction));
        }

        void FixedUpdate()
        {
            Vector2 wind = windVelocity;
            windVelocity = Vector2.zero;
            if (health.IsDead)
                rb.linearVelocity = Vector2.zero;
            else if (Time.time < shoveEndsAt)
                rb.linearVelocity = shoveVelocity;
            else if (eating)
                rb.linearVelocity = wind;
            else if (IsDashing)
                rb.linearVelocity = dashDirection * stats.dashSpeed + wind;
            else if (Time.time < stepEndsAt)
                rb.linearVelocity = stepVelocity + wind;
            else
            {
                float walk = stats.moveSpeed * (1f + stats.speedPerPoint * Attributes.Speed);
                // Atacando, o ninja anda na fração da arma: a katana mais devagar, a lança parada, o sai solto.
                float speed = Time.time < attackEndsAt ? walk * weapon.moveWhileAttacking : walk;
                rb.linearVelocity = move.ReadValue<Vector2>() * speed + wind;
            }
        }

        // Sem carga o tiro é recusado e o HUD pisca o Ki vazio: sem aviso, o botão parece quebrado.
        void ThrowShuriken(Vector2 aimDirection)
        {
            if (!ki.TrySpend(stats.shurikenCost))
            {
                KiRefused?.Invoke();
                return;
            }
            var shot = new Projectile.Shot
            {
                Frames = shurikenFrames,
                FrameTime = 0.08f,
                Speed = stats.shurikenSpeed,
                Damage = stats.shurikenDamage,
                Knockback = 0.5f,
                Targets = enemyMask,
                Radius = stats.shurikenRadius,
                Spin = stats.shurikenSpin,
            };
            // Sai do mesmo ponto do golpe, no meio do corpo, e não dos pés.
            Projectile.Fire(shot, slash.transform.position, aimDirection);
            if (feedback != null)
                feedback.PlayClip(shurikenSound);
        }

        // Cai no ponto do cursor: o círculo avisa e, depois do atraso, o raio acerta quem estiver dentro.
        void CastRaiton()
        {
            if (!ki.TrySpend(stats.raitonCost))
            {
                KiRefused?.Invoke();
                return;
            }
            Vector2 at = cam.ScreenToWorldPoint(aim.ReadValue<Vector2>());
            var strike = Instantiate(raitonStrike);
            strike.gameObject.SetActive(true);
            strike.Show(at, stats.raitonRadius, stats.raitonDelay);
            StartCoroutine(StrikeLater(strike));
        }

        System.Collections.IEnumerator StrikeLater(CircleStrike strike)
        {
            yield return new WaitForSeconds(stats.raitonDelay);
            if (strike == null)
                yield break;
            strike.Strike(stats.raitonDamage);
            Destroy(strike.gameObject);
        }

        // A lufada: empurra os inimigos comuns em volta e apaga os tiros que miram o ninja; sem dano.
        void CastFuton()
        {
            if (!ki.TrySpend(stats.futonCost))
            {
                KiRefused?.Invoke();
                return;
            }
            Vector2 center = transform.position;
            if (futonFrames != null && futonFrames.Length > 0)
                FxSprite.Play(futonFrames, futonFrameTime, center);
            var filter = ContactFilter2D.noFilter;
            filter.SetLayerMask(enemyMask);
            filter.useTriggers = true;
            int count = Physics2D.OverlapCircle(center, stats.futonRadius, filter, futonHits);
            // O mesmo inimigo pode ter dois colliders: cada um é empurrado uma vez.
            pushed.Clear();
            for (int i = 0; i < count; i++)
            {
                var enemy = futonHits[i].GetComponentInParent<EnemyBrain>();
                if (enemy == null || pushed.Contains(enemy))
                    continue;
                pushed.Add(enemy);
                enemy.Push((Vector2)enemy.transform.position - center, stats.futonKnockback);
            }
            Projectile.Erase(center, stats.futonRadius, playerMask);
        }

        // O giro fica centrado no ninja; o arco (a foice) vai afastado para a mira, como o golpe normal da arma. O
        // desenho cresce para cobrir o alcance sem mudar a área.
        Strike OwnFinisherStrike() => new Strike
        {
            Reach = weapon.finisherReach,
            Angle = weapon.finisherAngle,
            Damage = Forge.Damage(weapon, weapon.finisherDamage) + Attributes.Strength,
            Knockback = weapon.finisherKnockback,
            Frames = weapon.finisherFrames,
            EffectAngle = weapon.finisherAngle < 360f ? weapon.effectAngle : 0f,
            EffectForward = weapon.finisherAngle < 360f ? weapon.effectForward : 0f,
            EffectScale = weapon.finisherEffectScale,
        };

        // Troca a arma e devolve a que estava na mão, para ficar no chão (design, seção 4). O combo e a
        // recarga nascem de novo: com os da arma velha, a lança herdaria o 3º golpe da katana.
        public WeaponStats Equip(WeaponStats next)
        {
            var previous = weapon;
            weapon = next;
            // A recarga entra no contador: a janela do combo conta de quando o próximo golpe já pode sair.
            combo = new ComboCounter(weapon.comboSteps, stats.comboWindow, weapon.attackCooldown);
            attackCooldown = new Cooldown(weapon.attackCooldown);
            return previous;
        }

        // Os equipáveis e os amuletos entram por aqui. O equipável muda só o máximo da vida e do Ki (pôr não enche, tirar
        // corta o que passar); o amuleto soma ao máximo e chega cheio (design, seção 4).
        public void EquipItem(AttributeBonus item)
        {
            Attributes.Equip(item);
            health.SetMax(Attributes.Health);
            ki.SetMax(Attributes.Ki);
        }

        public void UnequipItem(AttributeBonus item)
        {
            Attributes.Unequip(item);
            health.SetMax(Attributes.Health);
            ki.SetMax(Attributes.Ki);
        }

        // Põe o equipável num espaço e devolve o que saiu, para ficar no chão. Tira o que saiu antes de pôr o novo:
        // assim a troca corta o máximo e não enche, e trocar a Contas de Oração no chão não enche o Ki (design, seção 4).
        public ItemStats PickUp(ItemStats item)
        {
            var left = Equipment.Put(item);
            if (left != null)
                UnequipItem(left.Bonus);
            EquipItem(item.Bonus);
            return left;
        }

        // Guardados para o altar salvar quais foram pegos.
        readonly List<ItemStats> amulets = new List<ItemStats>();
        public IReadOnlyList<ItemStats> Amulets => amulets;

        public void AddAmulet(ItemStats amulet)
        {
            amulets.Add(amulet);
            var bonus = amulet.Bonus;
            Attributes.AddAmulet(bonus);
            health.AddToMax(bonus.Health);
            ki.AddToMax(bonus.Ki);
        }

        // O altar devolve os onigiris; o renascer e o "Continuar" voltam de vida cheia (design, seções 3 e 4).
        public void RefillOnigiris() => provisions.Refill();
        public void HealFull() => health.Heal(health.Max);

        // Empurra o ninja sem tirar vida: o Oni afasta o ninja na virada da fase (design, seção 6).
        public void Shove(Vector2 direction, float distance)
        {
            if (health.IsDead)
                return;
            shoveVelocity = direction.normalized * (distance / stats.shoveDuration);
            shoveEndsAt = Time.time + stats.shoveDuration;
        }

        // Quem sopra chama a cada passo da física enquanto o vento pega o ninja: parou de chamar, parou o vento. Na ordem
        // dos FixedUpdate, o vento pode entrar um passo depois, o que não se nota.
        public void Wind(Vector2 velocity) => windVelocity = velocity;

        public void TakeDamage(int amount, Vector2 direction, float knockback = 1f)
        {
            if (IsDashing || health.IsDead)
                return;

            int before = health.Current;
            health.TakeDamage(amount, Time.time);
            if (health.Current == before)
                return;

            // Só golpe que tirou vida interrompe a comida; o que caiu na invulnerabilidade saiu cedo acima.
            StopEating();

            if (health.IsDead)
            {
                body.enabled = true;
                if (dashTrail != null)
                    dashTrail.emitting = false;
                // Cai para o lado para onde olhava: a arte própria tem a morte nas quatro direções.
                Play(CharacterAnimation.State(CharacterAction.Death, facing.Current));
                PlaySound(Sfx.Death);
                if (feedback != null)
                    hideAt = Time.time + feedback.SpawnSmoke(transform.position);
                return;
            }

            // O pacote não tem animação de dano: flash branco no golpe e piscada durante a invulnerabilidade.
            hurtEndsAt = Time.time + stats.hurtInvulnerability;
            PlaySound(Sfx.Hurt);
            if (feedback != null)
                feedback.Flash(body);
        }

        // A arma na mão aponta para onde o golpe foi; atrás do corpo quando a mira é para cima.
        void ShowWeaponInHand(bool attacking)
        {
            if (weaponInHand == null)
                return;
            weaponInHand.enabled = attacking && weapon.inHandSprite != null;
            if (!weaponInHand.enabled)
                return;
            weaponInHand.sprite = weapon.inHandSprite;
            weaponInHand.transform.position = slash.transform.position + (Vector3)(attackDirection * stats.handDistance);
            // A lâmina aponta para baixo na folha: girar 90° a mais deixa ela na direção do golpe.
            float degrees = Mathf.Atan2(attackDirection.y, attackDirection.x) * Mathf.Rad2Deg + 90f;
            weaponInHand.transform.rotation = Quaternion.Euler(0f, 0f, degrees);
            weaponInHand.sortingOrder = body.sortingOrder + (attackDirection.y > 0.1f ? -1 : 1);
        }

        void StartEating(float now)
        {
            eating = true;
            eatStartedAt = now;
            eatEndsAt = now + stats.eatDuration;
            if (sfx != null && eatSound != null)
                sfx.PlayOneShot(eatSound);
            AnimateEatEffect(now);
        }

        // O onigiri só é gasto aqui, no fim; a mesma consulta do começo decide se ainda vale comer.
        void FinishEating()
        {
            health.Heal(provisions.Eat(health.Current, health.Max));
            StopEating();
        }

        // Interromper não gasta nada: o onigiri continua na conta.
        void StopEating()
        {
            eating = false;
            if (eatEffect != null)
                eatEffect.enabled = false;
        }

        void AnimateEatEffect(float now)
        {
            if (eatEffect == null || eatEffectFrames.Length == 0)
                return;
            int frame = Mathf.FloorToInt((now - eatStartedAt) / eatEffectFrameTime) % eatEffectFrames.Length;
            eatEffect.sprite = eatEffectFrames[frame];
            eatEffect.enabled = true;
        }

        void PlaySound(Sfx sound)
        {
            if (feedback != null)
                feedback.Play(sound);
        }

        void Play(string state)
        {
            if (state == playingState)
                return;

            playingState = state;
            animator.Play(state, 0, 0f);
        }

        Vector2 AimDirection()
        {
            Vector2 mouse = cam.ScreenToWorldPoint(aim.ReadValue<Vector2>());
            var direction = mouse - (Vector2)slash.transform.position;
            return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.right;
        }

        static Vector2 SnapTo8(Vector2 direction)
        {
            float angle = Mathf.Round(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg / 45f) * 45f * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
