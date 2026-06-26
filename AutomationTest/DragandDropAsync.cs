using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class DragandDropAsync
    {
        [Test]
        public async Task Check()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            await context.Tracing.StartAsync(new()
            {
                Screenshots = true,
                Snapshots=true
            });

            var page = await context.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            await page.DragAndDropAsync("//div[@id='draggable']", "//div[@id='droppable']");
            await page.WaitForTimeoutAsync(5000);
            await context.Tracing.StopAsync(new()
            {
                Path = "C:\\Automation_Test\\Automation_Test\\Automation_Test\\Traces\\trace.zip"
            });
            await page.ClickAsync("//input[@id='name']", new PageClickOptions
            {
                Button = MouseButton.Right
            });
            await page.WaitForTimeoutAsync(5000);
        }
    }
}
