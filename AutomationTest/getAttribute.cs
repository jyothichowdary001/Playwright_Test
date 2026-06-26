using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class getAttribute
    {
        [Test]
        public async Task Title()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            var data = await page.Locator("//input[@name='username']").GetAttributeAsync("name");
        }
    }
}
