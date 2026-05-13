using Microsoft.AspNetCore.Mvc;
using FoodDelivery.BLL.Services;
using FoodDelivery.BLL.DTOs;

namespace FoodDelivery.UI.Controllers;

public class MenuController : Controller
{
    private readonly MenuService _menuService;
    private readonly OrderService _orderService;

    public MenuController(MenuService menuService, OrderService orderService)
    {
        _menuService = menuService;
        _orderService = orderService;
    }

    public async Task<IActionResult> Index(DayOfWeek? day, string searchQuery)
    {
        DayOfWeek currentDay;

        if (day.HasValue)
        {
            currentDay = day.Value;
        }
        else
        {
            currentDay = DateTime.Now.DayOfWeek;
        }

        ViewBag.SelectedDay = currentDay;
        ViewBag.SearchQuery = searchQuery;

        List<DishDTO> menuList = await _menuService.GetMenuForDayAsync(currentDay, searchQuery);

        if (menuList.Count == 0 && string.IsNullOrWhiteSpace(searchQuery) == false)
        {
            List<DayOfWeek> alternativeDays = await _menuService.GetDaysForDishAsync(searchQuery);
            ViewBag.AlternativeDays = alternativeDays;
        }

        return View(menuList);
    }

    public async Task<IActionResult> Order(List<int> selectedIds, DayOfWeek currentDay)
    {
        if (selectedIds != null && selectedIds.Count > 0)
        {
            try
            {
                double totalSum = await _orderService.CreateOrderAsync(selectedIds);

                TempData["Message"] = "Замовлення успішно оформлено!";
                TempData["TotalAmount"] = totalSum.ToString("0.00");
            }
            catch (InvalidOperationException exception)
            {
                TempData["Error"] = exception.Message;
            }
        }
        else
        {
            TempData["Error"] = "Будь ласка, оберіть хоча б одну страву для замовлення.";
        }

        return RedirectToAction("Index", new { day = currentDay });
    }

    public async Task<IActionResult> Orders()
    {
        List<OrderDTO> myOrders = await _orderService.GetAllOrdersAsync();
        return View(myOrders);
    }

    public async Task<IActionResult> CancelOrder(int id)
    {
        await _orderService.CancelOrderAsync(id);
        TempData["Message"] = $"Ваше замовлення №{id} було успішно скасовано.";

        return RedirectToAction("Orders");
    }
}