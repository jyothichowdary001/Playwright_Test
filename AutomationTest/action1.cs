using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;

namespace Automation_Test.AutomationTest
{
    public class action1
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
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            //await page.Locator("//input[@id='name']").FillAsync("jyothi");
            // var value = await page.Locator("//input[@id='name']").InputValueAsync();
            var value = await page.Locator("//h1[contains(.,'Automation Testing Practice')]").InnerTextAsync();
            Console.WriteLine(value);


        }
    }
}
