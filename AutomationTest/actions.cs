using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class actions
    {
        [Test]
        public async Task LaunchBrowser()
        {
            using var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            await page.GotoAsync("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            await page.Locator("//input[@name='username']").FillAsync("Admin");
            await page.Locator("//input[@name='password']").FillAsync("admin123");
            await page.Locator("//button[@type='submit']").ClickAsync();
            var data = await page.Locator("//h6[contains(.,'Dashboard')]").TextContentAsync();
            Console.WriteLine(data);
            if(data.Equals("Dashboard"))
            {
                Console.WriteLine("Test passed");
            }
            else
            {
                Console.WriteLine("Test failed");
            }


        }
    }
}
