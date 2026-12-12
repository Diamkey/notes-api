using Domain.Entities;
using Domain.Exceptions;
using FluentAssertions;
using UnitTests.Fakes;

namespace UnitTests.Domain.Entities;

public class NoteTests
{
        [Fact]
        public void Create_WithValidContent_ShouldCreateNote()
        {
            // Arrange
            var content = "Test note content";
            var userId = Guid.NewGuid();
            
            // Act
            var note = Note.Create(userId, content);
            
            // Assert
            note.Should().NotBeNull();
            note.Id.Should().NotBeEmpty();
            note.Content.Should().Be(content);
            note.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Create_WithWhitespaceContent_ShouldCreateNoteWithTrimmedContent()
        {
            // Arrange
            var content = "  Test note content  ";
            var userId = Guid.NewGuid();

            // Act
            var note = Note.Create(userId, content);

            // Assert
            note.Content.Should().Be("Test note content");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Create_WithEmptyOrWhitespaceContent_ShouldThrowNoteContentEmptyException(string content)
        {
            // Arrange
            var userId = Guid.NewGuid();
            
            // Act
            var act = () => Note.Create(userId, content);
            
            // Assert
            act.Should().Throw<NoteContentEmptyException>();
        }
        
        [Fact]
        public void Create_WithTimeProvider_ShouldCreateNoteWithTimeProvider()
        {
            // Arrange
            var content = "Test note content";
            var fixedTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var timeProvider = new FakeTimeProvider(fixedTime);
            var userId = Guid.NewGuid();
            
            // Act
            var note = Note.Create(userId, content, timeProvider);
            
            // Assert
            note.CreatedAt.Should().BeCloseTo(fixedTime, TimeSpan.FromSeconds(1));
        }
        
        [Fact]
        public void Update_WithValidContent_ShouldUpdateNote()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var note = Note.Create(userId, "content");
            var updatedContent = "Updated content";
            
            // Act
            note.Update(updatedContent);
            
            // Assert
            note.Content.Should().Be(updatedContent);
            note.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public void Update_WithWhitespaceContent_ShouldUpdateNoteWithTrimmedContent()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var note = Note.Create(userId, "content");
            
            // Act
            note.Update("  updated content  ");

            // Assert
            note.Content.Should().Be("updated content");
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Update_WithEmptyOrWhitespaceContent_ShouldThrowNoteContentEmptyException(string content)
        {
            // Arrange
            var userId = Guid.NewGuid();
            var note = Note.Create(userId, "content");
            
            // Act
            var act = () => note.Update(content);
            
            // Assert
            act.Should().Throw<NoteContentEmptyException>();
        }
        
        [Fact]
        public void Update_WithTimeProvider_ShouldUpdateNoteWithTimeProvider()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var note = Note.Create(userId, "content");
            var fixedTime = new DateTimeOffset(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);
            var timeProvider = new FakeTimeProvider(fixedTime);
            
            // Act
            note.Update("updated content", timeProvider);
            
            // Assert
            note.UpdatedAt.Should().BeCloseTo(fixedTime, TimeSpan.FromSeconds(1));
        }
}