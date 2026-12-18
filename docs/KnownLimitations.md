# Known limitations

These aren't bugs waiting for a fix. They're known, understood and here to stay, for the reasons given.

## UTF-8 is left to the app to enable

🔥 Windows Terminal supports emojis, but you must enable UTF-8. DviZeConsole doesn't turn it on for you,
as it affects the whole app.

```csharp
public static async Task Main(string[] args)
{
    Console.OutputEncoding = Encoding.UTF8;
    // ...
}
```

## Style support varies by terminal

Not every terminal renders every style. Where a style isn't supported, the terminal shows the text without it.

The classic Windows conhost has limited style support, while Microsoft's modern
[Windows Terminal](https://apps.microsoft.com/detail/9n0dx20hk701) supports every style.

## An occasional empty row

With colors on, DviZeConsole ends each line with a few extra ANSI commands to keep background colors consistent across
terminals. When a line ends exactly at the window's edge, this causes an extra empty row. In practice, it doesn't happen
often.

See the comment on `WriteLine` in [DviZeConsoleWriter.cs](../src/DviZeConsoleWriter.cs) for the full story.

## Background colors shifting when the terminal is resized

When the terminal is resized, it rearranges what's already on screen to match the new width. Each terminal handles this
differently, and in some, background colors shift. It affects only what was on screen at the time of the resize, and new
output comes out as it should.

Microsoft's modern [Windows Terminal](https://apps.microsoft.com/detail/9n0dx20hk701) handles this better than the
classic Windows conhost.

## No API for writing to the console outside logging

DviZeConsole only formats what's logged through `ILogger`. It isn't meant for building interactive console apps, and
there are no plans to change that.

The `DviZeConsoleWriter` class that templates write through was designed with this use in mind, but how it would be
synchronized with the logger's own writes hasn't been explored.
