namespace ContadorManual.GUI
{
    public partial class MainPage : ContentPage
    {
        //_conteo lleva el control de la app
        int _conteo = 0;
        public MainPage()
        {
            InitializeComponent();
            
            ConteoLabel.Text = _conteo.ToString(); //Sincronizamos
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            this._conteo++;
            ConteoLabel.Text = _conteo.ToString(); //Sincronizamos
        }

        private void Button_Clicked_2(object sender, EventArgs e)
        {
            this._conteo = 0;
            ConteoLabel.Text = _conteo.ToString(); //Sincronizamos
        }
    }

}
