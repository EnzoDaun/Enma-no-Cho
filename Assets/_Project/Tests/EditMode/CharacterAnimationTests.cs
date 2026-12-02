using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class CharacterAnimationTests
    {
        [Test]
        public void Walk_IsActionAndDirection()
        {
            Assert.AreEqual("walk_up", CharacterAnimation.State(CharacterAction.Walk, Direction.Up),
                "o estado é a ação e a direção, como o nome do clipe (walk_up)");
        }

        [Test]
        public void Death_FacingLeft_IsDeathLeft()
        {
            Assert.AreEqual("death_left", CharacterAnimation.State(CharacterAction.Death, Direction.Left),
                "a arte própria tem a morte nas quatro direções: quem morre olhando para a esquerda cai para a esquerda");
        }

        [Test]
        public void Death_FacingDown_IsDeathDown()
        {
            Assert.AreEqual("death_down", CharacterAnimation.State(CharacterAction.Death, Direction.Down),
                "a morte olhando para a câmera também leva a direção, como as outras");
        }
    }
}
