using NUnit.Framework;
using TaskManager.Models;
using TaskManager.Models.Enums;

namespace TaskManager.Tests
{
    [TestFixture]
    public class SimpleTests
    {
        [Test]
        public void TaskItem_NewInstance_DefaultsAreCorrect()
        {
            // Arrange & Act
            var task = new TaskItem();

            // Assert
            Assert.AreEqual(0, task.Id);
            Assert.AreEqual(string.Empty, task.Title);
            Assert.AreEqual(1, task.Priority);
            Assert.AreEqual(TaskState.New, task.Status);
        }

        [Test]
        public void TaskItem_CanSetTitle()
        {
            // Arrange
            var task = new TaskItem();
            var expected = "Моя тестовая задача";

            // Act
            task.Title = expected;

            // Assert
            Assert.AreEqual(expected, task.Title);
        }

        [Test]
        public void TaskItem_CanSetPriority()
        {
            // Arrange
            var task = new TaskItem();
            var expected = 3;

            // Act
            task.Priority = expected;

            // Assert
            Assert.AreEqual(expected, task.Priority);
        }

        [Test]
        public void TaskState_EnumValues_AreCorrect()
        {
            Assert.AreEqual(0, (int)TaskState.New);
            Assert.AreEqual(1, (int)TaskState.InProgress);
            Assert.AreEqual(2, (int)TaskState.Review);
            Assert.AreEqual(3, (int)TaskState.Completed);
            Assert.AreEqual(4, (int)TaskState.Cancelled);
        }
    }
}