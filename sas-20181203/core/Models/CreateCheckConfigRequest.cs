// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateCheckConfigRequest : TeaModel {
        /// <summary>
        /// <para>The list of check items added to the policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;CheckId&quot;:&quot;3&quot;,&quot;SectionId&quot;:513}]</para>
        /// </summary>
        [NameInMap("AddedCheck")]
        [Validation(Required=false)]
        public List<CreateCheckConfigRequestAddedCheck> AddedCheck { get; set; }
        public class CreateCheckConfigRequestAddedCheck : TeaModel {
            /// <summary>
            /// <para>The ID of the check item.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~ListCheckResult~~">ListCheckResult</a> operation to obtain the check item ID.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("CheckId")]
            [Validation(Required=false)]
            public long? CheckId { get; set; }

            /// <summary>
            /// <para>The section ID of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>513</para>
            /// </summary>
            [NameInMap("SectionId")]
            [Validation(Required=false)]
            public long? SectionId { get; set; }

        }

        /// <summary>
        /// <para>Configures the check policy by using the specified regulation IDs.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListCheckResult~~">ListCheckResult</a> operation to obtain the regulation IDs. If the ConfigStandardIds parameter is configured, this parameter does not take effect.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("ConfigRequirementIds")]
        [Validation(Required=false)]
        public CreateCheckConfigRequestConfigRequirementIds ConfigRequirementIds { get; set; }
        public class CreateCheckConfigRequestConfigRequirementIds : TeaModel {
            /// <summary>
            /// <para>The regulation IDs to be added to the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[17,20,5,2,9]</para>
            /// </summary>
            [NameInMap("AddIds")]
            [Validation(Required=false)]
            public List<long?> AddIds { get; set; }

            /// <summary>
            /// <para>The regulation IDs to be removed from the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[1,5,29,91]</para>
            /// </summary>
            [NameInMap("RemoveIds")]
            [Validation(Required=false)]
            public List<long?> RemoveIds { get; set; }

        }

        /// <summary>
        /// <para>Configures the check policy by using the specified standard IDs.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListCheckResult~~">ListCheckResult</a> operation to obtain the standard IDs.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;AddIds&quot;:[17,20,5,2,9]}</para>
        /// </summary>
        [NameInMap("ConfigStandardIds")]
        [Validation(Required=false)]
        public CreateCheckConfigRequestConfigStandardIds ConfigStandardIds { get; set; }
        public class CreateCheckConfigRequestConfigStandardIds : TeaModel {
            /// <summary>
            /// <para>The standard IDs to be added to the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[17,20,5,2,9]</para>
            /// </summary>
            [NameInMap("AddIds")]
            [Validation(Required=false)]
            public List<long?> AddIds { get; set; }

            /// <summary>
            /// <para>The standard IDs to be removed from the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[1,5,29,91]</para>
            /// </summary>
            [NameInMap("RemoveIds")]
            [Validation(Required=false)]
            public List<long?> RemoveIds { get; set; }

        }

        /// <summary>
        /// <para>The execution time in a cycle. The value indicates the day of the week.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[1, 2, 3, 4, 5]</para>
        /// </summary>
        [NameInMap("CycleDays")]
        [Validation(Required=false)]
        public List<int?> CycleDays { get; set; }

        /// <summary>
        /// <para>The specific days of the month for reminders. Valid values: 1 to 31.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[1,2]</para>
        /// </summary>
        [NameInMap("DaysOfMonth")]
        [Validation(Required=false)]
        public List<int?> DaysOfMonth { get; set; }

        /// <summary>
        /// <para>Specifies whether to check new check items by default when new check items are added to the selected regulations. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Enabled.</description></item>
        /// <item><description><b>false</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableAddCheck")]
        [Validation(Required=false)]
        public bool? EnableAddCheck { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic periodic detection. Valid values:</para>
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
        /// <para>The timestamp of the end time. Unit: milliseconds.</para>
        /// <remarks>
        /// <para>The interval between the start timestamp and the end timestamp cannot exceed <b>7</b> days.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public int? EndTime { get; set; }

        /// <summary>
        /// <para>The end time of the policy execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32399</para>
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
        /// <para>DAILY</para>
        /// </summary>
        [NameInMap("Frequency")]
        [Validation(Required=false)]
        public string Frequency { get; set; }

        /// <summary>
        /// <para>The list of check items removed from the policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;CheckId&quot;:&quot;3&quot;,&quot;SectionId&quot;:513}]</para>
        /// </summary>
        [NameInMap("RemovedCheck")]
        [Validation(Required=false)]
        public List<CreateCheckConfigRequestRemovedCheck> RemovedCheck { get; set; }
        public class CreateCheckConfigRequestRemovedCheck : TeaModel {
            /// <summary>
            /// <para>The ID of the check item.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~ListCheckResult~~">ListCheckResult</a> operation to obtain the check item ID.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("CheckId")]
            [Validation(Required=false)]
            public long? CheckId { get; set; }

            /// <summary>
            /// <para>The section ID of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>513</para>
            /// </summary>
            [NameInMap("SectionId")]
            [Validation(Required=false)]
            public long? SectionId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the member account in the resource directory (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1766185894104xxx</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The timestamp of the start time. Unit: milliseconds.</para>
        /// <remarks>
        /// <para>The interval between the start timestamp and the end timestamp cannot exceed <b>7</b> days.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public int? StartTime { get; set; }

        /// <summary>
        /// <para>The start time of the policy execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25200</para>
        /// </summary>
        [NameInMap("StartTimeSeconds")]
        [Validation(Required=false)]
        public int? StartTimeSeconds { get; set; }

        /// <summary>
        /// <para>The policy name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Custom baseline policy</para>
        /// </summary>
        [NameInMap("StrategyName")]
        [Validation(Required=false)]
        public string StrategyName { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the automatically generated system configuration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Yes.</description></item>
        /// <item><description><b>false</b>: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SystemConfig")]
        [Validation(Required=false)]
        public bool? SystemConfig { get; set; }

        /// <summary>
        /// <para>This parameter is not required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The list of cloud service providers.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;ALIYUN&quot;]</para>
        /// </summary>
        [NameInMap("Vendors")]
        [Validation(Required=false)]
        public List<string> Vendors { get; set; }

    }

}
