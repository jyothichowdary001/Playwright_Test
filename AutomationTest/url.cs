using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class url
    {
        [Test]
        public async Task GetUrl()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login");
            string url = page.Url;
            Console.WriteLine(url);
            if(url.Equals("https://opensource-demo.orangehrmlive.com/web/index.php/auth/login"))
            {
                Console.WriteLine("url is correct");
                await page.Locator("//input[@name='username']").FillAsync("Admin");
                await page.Locator("//input[@name='password']").FillAsync("admin123");
                await page.Locator("//button[@type='submit']").ClickAsync();

            }
            else
            {
                Console.WriteLine("url is incorrect");
            }

        }
    }
}
