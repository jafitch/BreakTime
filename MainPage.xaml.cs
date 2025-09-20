namespace BreakTime;

public partial class MainPage : ContentPage
{
    private int _intSec;
    private int _intMin;
    private bool isRunning = false;
    private IDispatcherTimer _timer;
   public MainPage()
    {
        InitializeComponent();
        InitializeTimer();
        
        Title = "Break Time";
    }
   
    private void InitializeTimer()
    {
        _timer = Dispatcher.CreateTimer();
        _timer.Interval += TimeSpan.FromSeconds(1);
        _timer.Tick += SetTickCount;
    }


    private void BtnTake5_OnClicked(object sender, EventArgs e)
    {

        _timer.Stop();
        _intSec = 60;
        _intMin = 5;
        isRunning = true;
        _timer.Start();
        
    }

    private void BtnTake10_OnClicked(object sender, EventArgs e)
    {

        _timer.Stop();
        _intSec = 60;
        _intMin = 10;
        isRunning = true;
        _timer.Start();

    }

    private void BtnTake15_OnClicked(object sender, EventArgs e)
    {
        _timer.Stop();
        _intSec = 60;
        _intMin = 15;
        isRunning = true;
        _timer.Start();
    }

    private void SetTickCount(object sender, EventArgs e)
    {
         if (isRunning)
         {
             lblDisplay.Text = _intMin.ToString()+" minutes left";
             _intSec--;
             if (_intSec == 0)
             { 
                 _intMin--;
                 _intSec = 60;
                    
             }
                
             if (_intMin <= 0)
             {
                 lblDisplay.Text = "times up!";
                 if (frmMain.BackgroundColor == Colors.White)
                 {
                     frmMain.BackgroundColor = Colors.Red;
                 }
                 else
                 {
                     frmMain.BackgroundColor=Colors.White;
                 }
             }


         }

    }

}