using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
namespace FD
{
    public class M
    {
        public string t { get; set; }
        public decimal c { get; set; }
        public int p { get; set; }
        public string g { get; set; }
        public M() { }
        public M(string t, decimal c, int p, string g = "") { this.t = t; this.c = c; this.p = p; this.g = g; }
    }
    public class L
    {
        public M i { get; set; }
        public int q { get; set; }
        public L(M i, int q) { this.i = i; this.q = q; }
    }
    public abstract class O
    {
        public int n { get; set; }
        public string cn { get; set; }
        public string addr { get; set; }
        public string ph { get; set; }
        public DateTime ts { get; set; }
        public string st { get; set; }
        public List<L> lines { get; set; } = new List<L>();
        public string note { get; set; }
        public void Add(M item, int q = 1)
        {
            var ex = lines.FirstOrDefault(x => string.Equals(x.i.t, item.t, StringComparison.OrdinalIgnoreCase));
            if (ex != null) ex.q += q; else lines.Add(new L(item, q));
        }
        public void Rem(string title)
        {
            var ln = lines.FirstOrDefault(x => string.Equals(x.i.t, title, StringComparison.OrdinalIgnoreCase));
            if (ln != null) lines.Remove(ln);
        }
        public decimal Total()
        {
            decimal s = 0;
            foreach (var ln in lines) s += ln.i.c * ln.q;
            return s + DFee();
        }
        public virtual decimal DFee() => 100m;
        public int PT()
        {
            if (lines.Count == 0) return 0;
            int t = 0;
            foreach (var ln in lines) t += ln.i.p * ln.q;
            return t;
        }
        public void SetS(string s)
        {
            st = s;
            Console.WriteLine($"Статус заказа #{n} изменен на: {s}");
        }
        public void Info()
        {
            Console.WriteLine($"Заказ #{n} для {cn}");
            Console.WriteLine($"Телефон: {ph}");
            Console.WriteLine($"Адрес: {addr}");
            Console.WriteLine($"Статус: {st}");
            Console.WriteLine($"Сумма: {Total()} руб");
            if (!string.IsNullOrEmpty(note)) Console.WriteLine($"Примечания: {note}");
        }
        public void Detail()
        {
            Info();
            Console.WriteLine("Состав заказа:");
            foreach (var ln in lines) Console.WriteLine($"  {ln.i.t} x{ln.q} - {ln.i.c * ln.q} руб");
        }
    }
    public class OS : O
    {
        public OS(string client, string address, string phone) { cn = client; addr = address; ph = phone; ts = DateTime.Now; st = "Создан"; }
        public override decimal DFee()
        {
            var s = lines.Sum(x => x.i.c * x.q);
            if (s > 500m) return 0m;
            return 100m;
        }
    }
    public class OE : O
    {
        public OE(string client, string address, string phone) { cn = client; addr = address; ph = phone; ts = DateTime.Now; st = "Создан"; }
        public override decimal DFee() => 200m;
        public TimeSpan ET() => TimeSpan.FromMinutes(PT() + 30);
    }
    public class C
    {
        public List<M> it { get; } = new List<M>();
        public void A(M m) => it.Add(m);
        public void R(string t)
        {
            var x = it.Find(z => string.Equals(z.t, t, StringComparison.OrdinalIgnoreCase));
            if (x != null) it.Remove(x);
        }
        public M G(string t) => it.Find(z => string.Equals(z.t, t, StringComparison.OrdinalIgnoreCase));
        public List<M> GB(string g) => it.Where(x => x.g == g).ToList();
        public void Show()
        {
            Console.WriteLine("=== МЕНЮ ===");
            foreach (var x in it) Console.WriteLine($"{x.t} - {x.c} руб ({x.p} мин)");
        }
        public void SG()
        {
            var gs = it.Select(x => x.g).Distinct();
            foreach (var g in gs)
            {
                Console.WriteLine($"--- {g} ---");
                foreach (var x in GB(g)) Console.WriteLine($"  {x.t} - {x.c} руб");
            }
        }
    }
    public class S
    {
        private readonly C c;
        public List<O> os { get; } = new List<O>();
        private int cur = 1;
        public S(C c) { this.c = c; }
        public O CS(string client, string address, string phone)
        {
            var o = new OS(client, address, phone) { n = cur++ };
            os.Add(o);
            Console.WriteLine($"Создан обычный заказ #{o.n}");
            return o;
        }
        public O CE(string client, string address, string phone)
        {
            var o = new OE(client, address, phone) { n = cur++ };
            os.Add(o);
            Console.WriteLine($"Создан срочный заказ #{o.n}");
            return o;
        }
        public void AddTo(int num, string title, int q = 1)
        {
            var o = os.Find(x => x.n == num);
            var m = c.G(title);
            if (o != null && m != null) { o.Add(m, q); Console.WriteLine($"Добавлено {q} x {title} в заказ #{num}"); }
            else Console.WriteLine("Ошибка: не найден заказ или блюдо");
        }
        public void RemFrom(int num, string title)
        {
            var o = os.Find(x => x.n == num);
            if (o != null) { o.Rem(title); Console.WriteLine($"Удалено {title} из заказа #{num}"); }
        }
        public O G(int id) => os.Find(x => x.n == id);
        public List<O> GB(string name) => os.Where(x => x.cn != null && x.cn.ToLower().Contains(name.ToLower())).ToList();
        public void Proc(int num)
        {
            var o = G(num);
            if (o != null)
            {
                o.SetS("В обработке");
                Thread.Sleep(1000);
                o.SetS("Готовится");
                Thread.Sleep(1000);
                o.SetS("Доставляется");
                Thread.Sleep(1000);
                o.SetS("Доставлен");
            }
        }
        public void Cancel(int num)
        {
            var o = G(num);
            if (o != null && o.st != "Доставлен") o.SetS("Отменен");
        }
        public void PA()
        {
            Console.WriteLine("=== ВСЕ ЗАКАЗЫ ===");
            foreach (var o in os) { o.Info(); Console.WriteLine("---"); }
        }
        public void PD(int num)
        {
            var o = G(num);
            o?.Detail();
        }
    }
    public class B
    {
        public decimal Disc(O o, decimal pr)
        {
            if (pr < 0m || pr > 100m) { Console.WriteLine("Неверный процент скидки"); return o.Total(); }
            return o.Total() * (1 - pr / 100m);
        }
        public void PR(O o)
        {
            Console.WriteLine("=== ЧЕК ===");
            o.Detail();
            Console.WriteLine($"ИТОГО: {o.Total()} руб");
            Console.WriteLine("============");
        }
        public void PRD(O o, decimal pr)
        {
            Console.WriteLine("=== ЧЕК СО СКИДКОЙ ===");
            o.Detail();
            Console.WriteLine($"Скидка: {pr}%");
            Console.WriteLine($"ИТОГО: {Disc(o, pr)} руб");
            Console.WriteLine("=====================");
        }
    }
    public class F
    {
        public M Pz(string n, decimal pr) => new M(n, pr, 25, "Пицца");
        public M Sd(string n, decimal pr) => new M(n, pr, 10, "Салаты");
        public M Dr(string n, decimal pr) => new M(n, pr, 2, "Напитки");
        public M Ds(string n, decimal pr) => new M(n, pr, 5, "Десерты");
        public M Main(string n, decimal pr, int t) => new M(n, pr, t, "Основные блюда");
    }
    public class D
    {
        private readonly S s;
        private readonly B b;
        public D(S s, B b) { this.s = s; this.b = b; }
        public void Run()
        {
            Console.WriteLine("=== НАЧАЛО РАБОЧЕГО ДНЯ ===");
            foreach (var o in s.os.Where(x => x.st != "Доставлен" && x.st != "Отменен")) s.Proc(o.n);
        }
    }
    class App
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var f = new F();
            var cat = new C();
            cat.A(f.Pz("Карбонара", 560));
            cat.A(f.Pz("Неаполитана", 490));
            cat.A(f.Pz("Вегетариана", 510));
            cat.A(f.Sd("Овощной", 330));
            cat.A(f.Sd("Миланский", 430));
            cat.A(f.Dr("Лимонад", 130));
            cat.A(f.Dr("Айран", 90));
            cat.A(f.Ds("Эклер", 260));
            cat.A(f.Ds("Брауни", 310));
            var svc = new S(cat);
            var bill = new B();
            var disp = new D(svc, bill);
            var o1 = svc.CS("Мария Котова", "пр. Северный 14, кв. 22", "+79981234567");
            var o2 = svc.CE("Даниил Орлов", "ул. Солнечная 8, офис 3", "+79853334422");
            var o3 = svc.CS("Олег Жданов", "ул. Сиреневая 41", "+79912223344");
            svc.AddTo(o1.n, "Карбонара");
            svc.AddTo(o1.n, "Лимонад", 2);
            svc.AddTo(o1.n, "Эклер");
            svc.AddTo(o2.n, "Овощной");
            svc.AddTo(o2.n, "Айран");
            svc.AddTo(o2.n, "Неаполитана");
            svc.AddTo(o3.n, "Миланский");
            svc.AddTo(o3.n, "Вегетариана");
            svc.AddTo(o3.n, "Лимонад");
            svc.AddTo(o3.n, "Брауни");
            o1.note = "Не звонить, оставить у двери";
            Console.WriteLine("\n=== ИНФОРМАЦИЯ О ЗАКАЗАХ ===");
            svc.PA();
            Console.WriteLine("\n=== ДЕТАЛЬНАЯ ИНФОРМАЦИЯ О ЗАКАЗЕ 1 ===");
            svc.PD(o1.n);
            Console.WriteLine("\n=== МЕНЮ ПО КАТЕГОРИЯМ ===");
            cat.SG();
            Console.WriteLine("\n=== ОБРАБОТКА ЗАКАЗОВ ===");
            disp.Run();
            Console.WriteLine("\n=== ЧЕКИ ===");
            bill.PR(o1);
            bill.PRD(o2, 10);
            Console.WriteLine("\n=== ПОИСК ЗАКАЗОВ ===");
            foreach (var x in svc.GB("Мария")) x.Info();
            Console.WriteLine("\n=== ОТМЕНА ЗАКАЗА ===");
            svc.Cancel(o3.n);
            Console.WriteLine("\n=== ФИНАЛЬНЫЙ СТАТУС ===");
            svc.PA();
        }
    }
}
