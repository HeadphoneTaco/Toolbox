using NUnit.Framework;

namespace Toolbox.Core.Tests.PlayMode
{
    public class EditorCursorCaptureTests
    {
        [Test]
        public void StartsNotCaptured_AndStaysSoWithoutAClick()
        {
            EditorCursorCapture capture = new EditorCursorCapture();
            Assert.IsFalse(capture.Captured);

            capture.Update(true, false, false);
            Assert.IsFalse(capture.Captured, "a focused Game view alone does not capture the cursor");
        }

        [Test]
        public void ClickInFocusedGameView_Captures()
        {
            EditorCursorCapture capture = new EditorCursorCapture();
            capture.Update(true, false, true);
            Assert.IsTrue(capture.Captured);
        }

        [Test]
        public void ClickOutsideTheGameView_DoesNotCapture()
        {
            EditorCursorCapture capture = new EditorCursorCapture();
            capture.Update(false, false, true);
            Assert.IsFalse(capture.Captured);
        }

        [Test]
        public void Escape_Releases_UntilTheNextClick()
        {
            EditorCursorCapture capture = new EditorCursorCapture();
            capture.Update(true, false, true);
            capture.Update(true, true, false);
            Assert.IsFalse(capture.Captured);

            capture.Update(true, false, false);
            Assert.IsFalse(capture.Captured, "stays released without a click");

            capture.Update(true, false, true);
            Assert.IsTrue(capture.Captured);
        }

        [Test]
        public void LosingGameViewFocus_Releases()
        {
            EditorCursorCapture capture = new EditorCursorCapture();
            capture.Update(true, false, true);
            capture.Update(false, false, false);
            Assert.IsFalse(capture.Captured);
        }

        [Test]
        public void Request_CapturesOnlyWhenLockingWithAFocusedGameView()
        {
            EditorCursorCapture capture = new EditorCursorCapture();
            capture.Request(true, false);
            Assert.IsFalse(capture.Captured);

            capture.Request(true, true);
            Assert.IsTrue(capture.Captured);

            capture.Request(false, true);
            Assert.IsFalse(capture.Captured);
        }
    }
}
