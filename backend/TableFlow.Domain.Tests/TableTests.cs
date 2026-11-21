using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace TableFlow.Domain.Tests
{
    public class TableTests
    {
        //Constructor and identity tests

        [Fact]
        public void Constructor_ValidData_CreatesTable()
        {
            Table table = new Table(1, 1, "Table 1", 4);

            Assert.Equal(1, table.Id);
            Assert.Equal(1, table.VenueId);
            Assert.Equal("Table 1", table.Label);
            Assert.Equal(4, table.Capacity);
            Assert.True(table.IsActive);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidId_ThrowsArgumentOutOfRangeException(int invalidId)
        {
            Action act = () => new Table(invalidId, 1, "Table 1", 4);
            Assert.Throws<ArgumentOutOfRangeException>(act);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Constructor_InvalidVenueId_ThrowsArgumentOutOfRangeException(int invalidVenueId)
        {
            Action act = () => new Table(1, invalidVenueId, "Table 1", 4);
            Assert.Throws<ArgumentOutOfRangeException>(act);
        }

        [Fact]
        public void Constructor_InvalidId_IdentifiesParameterName()
        {
            int invalidId = 0;
            Action act = () => new Table(invalidId, 1, "Table 1", 4);
            var exception = Assert.Throws<ArgumentOutOfRangeException>(act);
            Assert.Equal("id", exception.ParamName);
        }

        [Fact]
        public void Constructor_InvalidVenueId_IdentifiesParameterName()
        {
            int invalidVenueId = 0;
            Action act = () => new Table(1, invalidVenueId, "Table 1", 4);
            var exception = Assert.Throws<ArgumentOutOfRangeException>(act);
            Assert.Equal("venueId", exception.ParamName);
        }

        // Label validation tests

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void Constructor_InvalidLabel_ThrowsArgumentException(string? invalidLabel)
        {
            Action act = () => new Table(1, 1, invalidLabel, 4);
            Assert.Throws<ArgumentException>(act);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(30)]
        public void Constructor_ValidLabel_CreatesTable(int validLength)
        {
            string validLabel = new string('A', validLength);
            Table table = new Table(1, 1, validLabel, 4);
            Assert.Equal(validLabel, table.Label);
        }

        [Fact]
        public void Constructor_LabelLongerThan30Characters_ThrowsArgumentException()
        {
            string longLabel = new string('A', 31);
            Action act = () => new Table(1, 1, longLabel, 4);
            Assert.Throws<ArgumentException>(act);
        }

        [Theory]
        [InlineData("  Table1   ")]
        [InlineData("Table1   ")]
        [InlineData("   Table1")]
        public void Constructor_LabelWithWhitespace_TrimsLabel(string labelWithWhitespace)
        {
            Table table = new Table(1, 1, labelWithWhitespace, 4);
            Assert.Equal("Table1", table.Label);
        }

        [Fact]
        public void Constructor_TrimmedLabelAtMaxLength_CreatesTable()
        {
            string labelWithWhitespace = new string('A', 30) + "    ";
            Table table = new Table(1, 1, labelWithWhitespace, 4);
            Assert.Equal(new string('A', 30), table.Label);
        }

        // Label updates tests

        [Fact]
        public void ChangeLabel_ValidLabel_UpdatesLabel()
        {
            Table table = new Table(1, 1, "Old Label", 4);
            table.ChangeLabel("New Label");
            Assert.Equal("New Label", table.Label);
        }

        [Fact]
        public void ChangeLabel_LabelWithWhitespace_TrimsLabel()
        {
            Table table = new Table(1, 1, "Old Label", 4);
            table.ChangeLabel("   New Label   ");
            Assert.Equal("New Label", table.Label);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
        public void ChangeLabel_InvalidLabel_ThrowsAndPreservesOriginalLabel(string? invalidLabel)
        {
            Table table = new Table(1, 1, "Old Label", 4);
            Action act = () => table.ChangeLabel(invalidLabel);
            Assert.Throws<ArgumentException>(act);
            Assert.Equal("Old Label", table.Label);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(30)]
        public void ChangeLabel_BoundaryLength_UpdatesLabel(int validLength)
        {
            Table table = new Table(1, 1, "Old Label", 4);
            string validLabel = new string('A', validLength);
            table.ChangeLabel(validLabel);
            Assert.Equal(validLabel, table.Label);
        }

        // Capacity validation tests

        [Theory]
        [InlineData(1)]
        [InlineData(4)]
        [InlineData(30)]
        public void Constructor_ValidCapacity_CreatesTable(int validCapacity)
        {
            Table table = new Table(1, 1, "Table 1", validCapacity);
            Assert.Equal(validCapacity, table.Capacity);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(31)]
        public void Constructor_InvalidCapacity_ThrowsArgumentException(int invalidCapacity)
        {
            Action act = () => new Table(1, 1, "Table 1", invalidCapacity);
            Assert.Throws<ArgumentException>(act);
        }

        [Fact]
        public void ChangeCapacity_ValidCapacity_UpdatesCapacity()
        {
            Table table = new Table(1, 1, "Table 1", 4);
            table.ChangeCapacity(10);
            Assert.Equal(10, table.Capacity);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(31)]
        public void ChangeCapacity_InvalidCapacity_ThrowsAndPreservesOriginalCapacity(int invalidCapacity)
        {
            Table table = new Table(1, 1, "Table 1", 4);
            Action act = () => table.ChangeCapacity(invalidCapacity);
            Assert.Throws<ArgumentException>(act);
            Assert.Equal(4, table.Capacity);
        }

        // Activation Status tests
        [Fact]
        public void Constructor_NewTable_IsActiveByDefault()
        {
            Table table = new Table(1, 1, "Table 1", 4);
            Assert.True(table.IsActive);
        }

        [Fact]
        public void DeactivateTable_ActiveTable_BecomesInActive()
        {
            Table table = new Table(1, 1, "Table 1", 4);
            table.DeactivateTable();
            Assert.False(table.IsActive);
        }

        [Fact]
        public void ActivateTable_InactiveTable_BecomesActive()
        {
            Table table = new Table(1, 1, "Table 1", 4);
            table.DeactivateTable();
            table.ActivateTable();
            Assert.True(table.IsActive);
        }

        [Fact]
        public void DeactiveTable_CalledMultipleTimes_RemainsInactive()
        {
            Table table = new Table(1, 1, "Table 1", 4);
            table.DeactivateTable();
            table.DeactivateTable();
            table.DeactivateTable();
            Assert.False(table.IsActive);
        }

        [Fact]
        public void ActivateTable_CalledMultipleTimes_RemainsActive()
        {
            Table table = new Table(1, 1, "Table 1", 4);
            table.DeactivateTable();
            table.ActivateTable();
            table.ActivateTable();
            table.ActivateTable();
            Assert.True(table.IsActive);
        }
    }
}
