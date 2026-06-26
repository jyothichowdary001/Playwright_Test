using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class frames
    {
        [Test]
        public async Task check()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://www.hyrtutorials.com/p/frames-practice.html");
            //var frame1 = page.Frame("frm2"); // used for frame()
            //await frame1.Locator("//input[@id='firstName']").FillAsync("test");

            //var frame1 = page.FrameLocator("#frm2");     //used for framelocator()
            // await frame1.Locator("//input[@id='firstName']").FillAsync("Jyothi");

            /*var frames = page.Frames;    // used for frames()
            var length = frames.Count;
            Console.WriteLine("length:" + length);
            foreach(var frame in frames )
            {
                Console.WriteLine(frame.Name);
                if(frame.Name== "frm2")
                {
                    await frame.Locator("//input[@id='firstName']").FillAsync("jyothi");
                }
            }*/

            var frames = page.Frames;    // using index
            var frame1=frames[4];
            await frame1.Locator("//input[@id='firstName']").FillAsync("jyothi");
            await page.WaitForTimeoutAsync(3000);

        }
    }
}
