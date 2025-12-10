namespace MyProject.Tests;

public class MathTests
{
    [Fact]
public void Concatenate_ShouldCombineStrings()
{
    var result = StringOperations.Concatenate("Hello", " World");
    Assert.Equal("Hello World", result);
}
}
