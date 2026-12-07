// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCheckConfigsResponseBody : TeaModel {
        /// <summary>
        /// <para>The collection of check policies.</para>
        /// </summary>
        [NameInMap("CheckConfigs")]
        [Validation(Required=false)]
        public List<ListCheckConfigsResponseBodyCheckConfigs> CheckConfigs { get; set; }
        public class ListCheckConfigsResponseBodyCheckConfigs : TeaModel {
            /// <summary>
            /// <para>The number of check items.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("CheckItemCount")]
            [Validation(Required=false)]
            public long? CheckItemCount { get; set; }

            /// <summary>
            /// <para>The number of associated cloud services.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("CloudProductCount")]
            [Validation(Required=false)]
            public long? CloudProductCount { get; set; }

            /// <summary>
            /// <para>The policy ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>90b6d732-8fe2-4bac-980f-xxxxxxx</para>
            /// </summary>
            [NameInMap("ConfigId")]
            [Validation(Required=false)]
            public string ConfigId { get; set; }

            /// <summary>
            /// <para>The specific days of the month for monthly reminders. Valid values: 1 to 31.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[1,2]</para>
            /// </summary>
            [NameInMap("DaysOfMonth")]
            [Validation(Required=false)]
            public List<int?> DaysOfMonth { get; set; }

            /// <summary>
            /// <para>The check cycle. You can specify multiple days, separated by commas. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: Monday.</description></item>
            /// <item><description><b>2</b>: Tuesday.</description></item>
            /// <item><description><b>3</b>: Wednesday.</description></item>
            /// <item><description><b>4</b>: Thursday.</description></item>
            /// <item><description><b>5</b>: Friday.</description></item>
            /// <item><description><b>6</b>: Saturday.</description></item>
            /// <item><description><b>7</b>: Sunday.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1,4</para>
            /// </summary>
            [NameInMap("DaysOfWeek")]
            [Validation(Required=false)]
            public List<int?> DaysOfWeek { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable automatic periodic checks. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Enabled.</description></item>
            /// <item><description><b>false</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableAutoCheck")]
            [Validation(Required=false)]
            public bool? EnableAutoCheck { get; set; }

            /// <summary>
            /// <para>The end time of the check. The value is the hour of the day (on the hour, 0 to 24). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>6</b>: The check ends between 00:00 and 06:00.</description></item>
            /// <item><description><b>12</b>: The check ends between 06:00 and 12:00.</description></item>
            /// <item><description><b>18</b>: The check ends between 12:00 and 18:00.</description></item>
            /// <item><description><b>24</b>: The check ends between 18:00 and 24:00.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public int? EndTime { get; set; }

            /// <summary>
            /// <para>The end time of policy execution. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86399</para>
            /// </summary>
            [NameInMap("EndTimeSeconds")]
            [Validation(Required=false)]
            public int? EndTimeSeconds { get; set; }

            /// <summary>
            /// <para>The frequency type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DAILY: Daily.</description></item>
            /// <item><description>WEEKLY: Weekly.</description></item>
            /// <item><description>MONTHLY: Monthly.</description></item>
            /// <item><description>6HOURLY: Every 6 hours.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>6HOURLY</para>
            /// </summary>
            [NameInMap("Frequency")]
            [Validation(Required=false)]
            public string Frequency { get; set; }

            /// <summary>
            /// <para>The creation time. Unit: milliseconds.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>1794559186000</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public string GmtCreateTime { get; set; }

            /// <summary>
            /// <para>The modification time. Unit: milliseconds.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>1796265447000</para>
            /// </summary>
            [NameInMap("GmtModifiedTime")]
            [Validation(Required=false)]
            public string GmtModifiedTime { get; set; }

            /// <summary>
            /// <para>Specifies whether the policy is the default policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsDefault")]
            [Validation(Required=false)]
            public bool? IsDefault { get; set; }

            /// <summary>
            /// <para>The start time of the check. The value is the hour of the day (on the hour, 0 to 23). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: The check starts between 00:00 and 06:00.</description></item>
            /// <item><description><b>6</b>: The check starts between 06:00 and 12:00.</description></item>
            /// <item><description><b>12</b>: The check starts between 12:00 and 18:00.</description></item>
            /// <item><description><b>18</b>: The check starts between 18:00 and 24:00.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public int? StartTime { get; set; }

            /// <summary>
            /// <para>The start time of policy execution. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>86399</para>
            /// </summary>
            [NameInMap("StartTimeSeconds")]
            [Validation(Required=false)]
            public int? StartTimeSeconds { get; set; }

            /// <summary>
            /// <para>The policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("StrategyName")]
            [Validation(Required=false)]
            public string StrategyName { get; set; }

            /// <summary>
            /// <para>Do not specify this parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7BC55C8F-226E-5AF5-9A2C-2EC43864****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
