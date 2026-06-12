using Almosabeh.Properties;
using System;
using System.Windows.Forms;

namespace Almosabeh
{
    public partial class FrmMain : Form
    {
        private static readonly Random _Random = new Random();
        private static readonly ushort NUMBER_OF_MILLISECONDS_IN_MINUTE = 60000;

        public FrmMain()
        {
            InitializeComponent();
            LoadDurationBetweenAlarms();
        }

        private bool _ClosedByXButton = true;

        private readonly static string[] TasbeehPhrases =
        {
            "سبحان الله",
            "الحمد لله",
            "الله أكبر",
            "لا إله إلا الله",
            "سبحان الله وبحمده",
            "سبحان الله العظيم",
            "لا حول ولا قوة إلا بالله",
            "أستغفر الله",
            "اللهم صل وسلم على نبينا محمد",
            "رضيت بالله ربًا وبالإسلام دينًا وبمحمد ﷺ نبيًا ورسولًا",
            "سبحان الله والحمد لله ولا إله إلا الله والله أكبر",
            "لا إله إلا الله وحده لا شريك له، له الملك وله الحمد وهو على كل شيء قدير",
            "أستغفر الله وأتوب إليه",
            "حسبي الله لا إله إلا هو عليه توكلت وهو رب العرش العظيم",
            "اللهم اغفر لي وارحمني واهدني وعافني وارزقني"
        };

        private void LoadDurationBetweenAlarms()
        {
            NudReminderIntervel.Value = Settings.Default.DurationBetweenAlarmsInMinutes;
        }

        private void SaveUserConfigs()
        {
            Settings.Default.DurationBetweenAlarmsInMinutes = ((ushort)NudReminderIntervel.Value);

            Settings.Default.Save();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            _ClosedByXButton = false;
            Application.Exit();
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_ClosedByXButton) return;

            e.Cancel = true;
            this.Hide();
        }

        private void TTasbeehTimer_Tick(object sender, EventArgs e)
        {
            NiTasbeehNotification.BalloonTipText = TasbeehPhrases[_Random.Next(TasbeehPhrases.Length)];
            NiTasbeehNotification.Visible = true;
            NiTasbeehNotification.ShowBalloonTip(10000);
        }

        private void ShowApp(object sender, EventArgs e)
        {
            this.Show();
        }

        private void NudReminderIntervel_ValueChanged(object sender, EventArgs e)
        {
            TTasbeehTimer.Interval = ((int)NudReminderIntervel.Value) * NUMBER_OF_MILLISECONDS_IN_MINUTE;
        }

        private void NiTasbeehNotification_BalloonTipClosed(object sender, EventArgs e)
        {
            NiTasbeehNotification.Visible = false;
        }

        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            SaveUserConfigs();
        }
    }
}
