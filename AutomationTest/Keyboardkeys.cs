using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class Keyboardkeys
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

            var page = await context.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            await page.Keyboard.PressAsync("Control+shift+p");
            await page.Keyboard.PressAsync("Enter");
            await page.Keyboard.PressAsync("arrow down");
            //await page.Locator("//input[@id='email']").TypeAsync("test@example.com");
            await page.Keyboard.TypeAsync("Hello, this is message");
            await page.Keyboard.DownAsync("shift");
            await page.Keyboard.UpAsync("shift");

        }
    }
}
