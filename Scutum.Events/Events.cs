using System.Collections.Generic;

namespace Scutum.IIoT.Events
{
    /// <summary>
    /// Tags值改变前事件
    /// </summary>
    /// <param name="tagItems"></param>
    public delegate void TagValueChangingEventHandler(List<Data.Dtos.TagDto> tagItems);

    /// <summary>
    /// Tags值改变后事件
    /// </summary>
    /// <param name="tagItems"></param>
    public delegate void TagValueChangedEventHandler(List<Data.Dtos.TagDto> tagItems);

    /// <summary>
    /// 参数项值改变前事件
    /// </summary>
    public delegate void ParamItemValueChangingEventHandler();

    /// <summary>
    /// 参数项值改变后事件
    /// </summary>
    public delegate void ParamItemValueChangedEventHandler();
    
    /// <summary>
    /// 触发报警处理
    /// </summary>
    public delegate void TriggerAlarmEventHandler();
}
