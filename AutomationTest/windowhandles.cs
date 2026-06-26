using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
 
    public class windowhandles
    {
        [Test]
        public async Task main()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://www.hyrtutorials.com/p/window-handles-practice.html");
            /*var newpageTask = context.WaitForPageAsync();    // using event()
            await page.Locator("//button[@id='newWindowBtn']").ClickAsync();
            var page2 = await newpageTask;*/

            await page.RunAndWaitForPopupAsync(async () =>   // using runandwaitforpopuoasync()
            {
                await page.Locator("//button[@id='newWindowBtn']").ClickAsync();
            });
            var pages = context.Pages;
            var length = pages.Count;
            Console.WriteLine("pages:" + length);
            var page2 = pages[1];
            await page2.BringToFrontAsync();
            //await page2.WaitForLoadStateAsync();
            await page2.Locator("//input[@id='firstName']").FillAsync("jyothi");
            await page2.WaitForTimeoutAsync(3000);
            string data = await page2.Locator("//input[@id='firstName']").InputValueAsync();
            Console.WriteLine("text:" + data);
            await page2.WaitForTimeoutAsync(3000);
            

        }
    }
}
