using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calm.Presentation.Converters;
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) {
        if (value is bool b) return b ? Visibility.Visible : Visibility.Collapsed;
        return Visibility.Collapsed;
    }

    /*
     * なるほど理解したぜ
     * Bindingには
     * 「Oneway」=ViewModelが変わるとUI更新、UIをいじってもViewModelは変わらないっていう一方通行
     * 「TwoWay」=ViewModelが変わってもUIをいじっても値は変わるっていう双方向の関係
     * 「OneTime」=初回だけ変更。その後値が変わってもUIは更新されない
     * 「OneWayToSource」=UIの値をVMに送りたいだけ
     * 
     * この四種類のバインド方法があって、ConvertBackは「Twoway」のUI→ViewModel方向に変換するときに呼ばれるものであって
     * 今回はViewModel→UIの一方向想定だからConvertBackがよばれたらおかしいということになる
     * だから万が一呼ばれたときに例外を出してログを出すと。
     * 
     * なるほどねほんま
     */
    public object ConvertBack(object value, Type targetType, object parameter, string language) {
        throw new NotImplementedException();
    }

}
