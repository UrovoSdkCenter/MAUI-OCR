namespace OCR_NET8
{
    using Com.Uocr;
    using Com.Uocr.Aidl;
    using Com.Uocr.Listener;
    using Microsoft.Maui.Controls.PlatformConfiguration;
#if ANDROID
    using Android.Content;
    using Android.App;
#endif

    public partial class MainPage : ContentPage
    {
#if ANDROID
        MStatuListener mStatuListener = null;
        MOCRListener mOCRListener = null;
#endif
        public MainPage()
        {
            InitializeComponent();
#if ANDROID
            mOCRListener = new MOCRListener(this);
            mStatuListener = new MStatuListener(this);

            UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
#endif
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            //获取输入框内容
            string path = InputEntry.Text;
#if ANDROID
            if (!UOCRManager.Instance.InitStatus)
            {
                ShowInfo("failed,not init yet, retry again");
                UOCRManager.Instance.BindService(GetAndroidContext(), mStatuListener);
                return;
            }
            UOCRManager.Instance.RecognizePath(path);
#endif
        }

        public void OnBindStatus(bool isBind)
        {
            ShowInfo($"OnBindStatus:{isBind}");
            if (isBind)
            {
#if ANDROID
                UOCRManager.Instance.RegisterCallback(mOCRListener);
                UOCRManager.Instance.InitAuth();
#endif
            }
        }

        private void ShowInfo(string v)
        {
            MainThread.BeginInvokeOnMainThread(new Action(() =>
            {
                InfoTv.Text = v;
            }));
        }
#if ANDROID
        class MStatuListener : StatusListener
        {
            MainPage mainPage = null;

            public MStatuListener(MainPage mainPage)
            {
                this.mainPage = mainPage;
            }

            public override void BindStatus(bool bind)
            {
                mainPage?.OnBindStatus(bind);
            }

        }

        class MOCRListener : OCRListener
        {
            MainPage mainPage = null;

            public MOCRListener(MainPage mainPage)
            {
                this.mainPage = mainPage;
            }

            public override void AuthRes(int code, string msg)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    mainPage?.ShowInfo($"AuthRes code:{code}, msg:{msg}");
                });
            }

            public override void OnRecognize(ResultRoot resultRoot)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    mainPage?.ShowInfo($"OnRecognize：{resultRoot?.Text}");
                });
            }
        }

        // 获取 Android Context
        private Context GetAndroidContext()
        {
        return Application.Context;

        }
#endif
    }

}
