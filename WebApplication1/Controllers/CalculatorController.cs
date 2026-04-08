using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Lab1.Models;

namespace Lab1.Controllers
{
    public class CalculatorController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Operations = new SelectList(new[]
            {
                new SelectListItem { Value = "+", Text = "Сложение (+)" },
                new SelectListItem { Value = "-", Text = "Вычитание (-)" },
                new SelectListItem { Value = "*", Text = "Умножение (*)" },
                new SelectListItem { Value = "/", Text = "Деление (/)" }
            }, "Value", "Text");

            return View(new CalculatorModel());
        }

        [HttpPost]
        public ActionResult Index(CalculatorModel model, string btn)
        {
            ViewBag.Operations = new SelectList(new[]
            {
                new SelectListItem { Value = "+", Text = "Сложение (+)" },
                new SelectListItem { Value = "-", Text = "Вычитание (-)" },
                new SelectListItem { Value = "*", Text = "Умножение (*)" },
                new SelectListItem { Value = "/", Text = "Деление (/)" }
            }, "Value", "Text");

            if (btn == "Очистить")
            {
                model.FirstOperand = 0;
                model.SecondOperand = 0;
                model.Operation = null;
                model.Result = 0;
            }
            else if (ModelState.IsValid)
            {
                switch (model.Operation)
                {
                    case "+":
                        model.Result = model.FirstOperand + model.SecondOperand;
                        break;
                    case "-":
                        model.Result = model.FirstOperand - model.SecondOperand;
                        break;
                    case "*":
                        model.Result = model.FirstOperand * model.SecondOperand;
                        break;
                    case "/":
                        model.Result = model.SecondOperand != 0
                            ? model.FirstOperand / model.SecondOperand
                            : 0;
                        break;
                }
                ViewBag.ExpectedResult = 42f;

                string expr = $"{model.FirstOperand} {model.Operation} {model.SecondOperand} = {model.Result}";
                Response.Cookies.Add(new HttpCookie("CalcResult", expr)
                {
                    Expires = DateTime.Now.AddMinutes(10)
                });
            }
            ModelState.Clear(); 
            return View(model);
        }

        public ActionResult Result()
        {
            string processed = "Нет данных о предыдущей операции";

            HttpCookie cookie = Request.Cookies["CalcResult"];
            if (cookie != null)
            {
                string expr = cookie.Value;
                int pos = expr.IndexOfAny(new[] { '=' });
                if (pos != -1)
                {
                    processed = expr.Substring(0, pos) + " равно " + expr.Substring(pos + 1).Trim();
                }
                else
                {
                    processed = expr;
                }
            }

            ViewBag.ProcessedExpression = processed;
            return View();
        }
    }
}