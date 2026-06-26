using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static Microsoft.Playwright.Assertions;

namespace Automation_Test.AutomationTest
{
    public class Mouseactions
    {
        [Test]
        public async Task Mouse()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            /*await page.DblClickAsync("//button[contains(text(),'Copy Text')]");
            var data = await page.Locator("//input[@id='field2']").InputValueAsync();
            Console.WriteLine(data);
            await Expect(page.Locator("//input[@id='field2']")).ToHaveValueAsync("Hello World!");*/

            await page.Locator("//button[contains(text(),'Point Me')]").HoverAsync();
            await page.Locator("//a[contains(text(),'Mobiles')]").ClickAsync();



        }
    }
}
