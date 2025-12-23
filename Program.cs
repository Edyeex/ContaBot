using System;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

class Program
{
    static void Main()
    {
        
        string usuario = "*****";
        string senha = "*****";
        string siteUrl = "https://app.vivo.com.br/web/invoice-center";
     

        Console.WriteLine("=== BAIXADOR DE CONTAS ===\n");

        Console.WriteLine("Que conta você quer baixar?");
        Console.WriteLine("1. Conta do Celular");
        Console.WriteLine("2. Outra conta (informe a URL)");
        Console.Write("Digite o número: ");
        string tipo = Console.ReadLine();

        string url;
        
        if (tipo == "1")
        {
            url = siteUrl;
        }
        else if (tipo == "2")
        {
            Console.Write("Opção indisponível.");
            url = Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Opção inválida!");
            url = siteUrl;
        }

        Console.WriteLine("\nAcessando...");
        
        // Chrome 
        var options = new ChromeOptions();
        options.AddArgument("--disable-blink-features=AutomationControlled");
        options.AddExcludedArgument("enable-automation");
        
        // Pasta de downloads
        string downloadFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
        options.AddUserProfilePreference("download.default_directory", downloadFolder);
        options.AddUserProfilePreference("download.prompt_for_download", false);
        
        var driver = new ChromeDriver(options);
        
        try
        {
            driver.Navigate().GoToUrl(url);
            Console.WriteLine($"Acessando: {url}");
            Thread.Sleep(3000);

            // Tenta login automatico
            if (url.Contains("vivo.com.br"))
            {
                Console.WriteLine("\nTentando preenchimento automático para Vivo...");
                TryLoginVivo(driver, usuario, senha);
            }

            // Caso o login não seja automático
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("INSTRUÇÕES:");
            Console.WriteLine("1. Faça o login se ele não foi automáticamente");
            Console.WriteLine("2. Resolva o CAPTCHA se aparecer");
            Console.WriteLine("3. Vá até a página da sua conta/fatura");
            Console.WriteLine("4. Clique para baixar a conta");
            Console.WriteLine("5. Volte aqui e pressione ENTER");
            Console.WriteLine(new string('=', 50));

            Console.WriteLine("\n Aguardando ...");
            
            
            Console.Write("\n\nPressione ENTER quando terminar o download...");
            Console.ReadLine();

            Console.WriteLine("Fechando navegador...");
            Thread.Sleep(1000);
            driver.Quit();
            Console.WriteLine($"Pronto! Verifique sua pasta de Downloads: {downloadFolder}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
            Console.WriteLine("Continuando com navegador aberto...");
            Console.ReadLine();
        }
        
        Console.ReadKey();
    }
    
    static void TryLoginVivo(IWebDriver driver, string usuario, string senha)
    {
        try
        {
            Thread.Sleep(1000);
            
            string[] usuarioSelectors = {
                "#username",
                "#user",
                "#email",
                "input[name='username']",
                "input[type='email']",
                ".login-field"
            };
            
            foreach (var selector in usuarioSelectors)
            {
                try
                {
                    var campo = driver.FindElement(By.CssSelector(selector));
                    campo.Clear();
                    campo.SendKeys(usuario);
                    Console.WriteLine($"✓ Usuário preenchido");
                    break;
                }
                catch { }
            }
            
            Thread.Sleep(1000);
            
            string[] senhaSelectors = {
                "#password",
                "#pass",
                "#senha",
                "input[name='password']",
                "input[type='password']"
            };
            
            foreach (var selector in senhaSelectors)
            {
                try
                {
                    var campo = driver.FindElement(By.CssSelector(selector));
                    campo.Clear();
                    campo.SendKeys(senha);
                    Console.WriteLine($"Senha preenchida");
                    break;
                }
                catch { }
            }
            
            Thread.Sleep(1000);

            string[] botaoSelectors = {
                "button[type='submit']",
                "#btnLogin",
                ".btn-login",
                "input[type='submit']",
                "#entrar"
            };
            
            foreach (var selector in botaoSelectors)
            {
                try
                {
                    driver.FindElement(By.CssSelector(selector)).Click();
                    Console.WriteLine($"login...");
                    Thread.Sleep(1000);
                    break;
                }
                catch { }
            }
            
            Thread.Sleep(1000); 
            if (!driver.Url.Contains("login") && !driver.PageSource.Contains("senha incorreta"))
            {
                Console.WriteLine("Login realizado!");
            }
            else
            {
                Console.WriteLine("Algo saiu errado, faça o login manualmente...");
            }
        }
        catch
        {
            Console.WriteLine("Não foi possível preencher automaticamente.");
            Thread.Sleep(100);
            Console.WriteLine("Faça o login manualmente.");
        }
    }
}