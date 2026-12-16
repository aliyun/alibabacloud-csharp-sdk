// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alikafka20190916.Models
{
    public class GetRiskListResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public long? Code { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetRiskListResponseBodyData Data { get; set; }
        public class GetRiskListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of instance risk items.</para>
            /// </summary>
            [NameInMap("RiskList")]
            [Validation(Required=false)]
            public List<GetRiskListResponseBodyDataRiskList> RiskList { get; set; }
            public class GetRiskListResponseBodyDataRiskList : TeaModel {
                /// <summary>
                /// <para>The creation timestamp. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1702545932000</para>
                /// </summary>
                [NameInMap("CreateTime")]
                [Validation(Required=false)]
                public long? CreateTime { get; set; }

                /// <summary>
                /// <para>The metric rating. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>A: Healthy.</description></item>
                /// <item><description>B: Sub-healthy.</description></item>
                /// <item><description>F: Poor.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>A</para>
                /// </summary>
                [NameInMap("GradeType")]
                [Validation(Required=false)]
                public string GradeType { get; set; }

                /// <summary>
                /// <para>Indicates whether the instance is healthy. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Healthy.</description></item>
                /// <item><description>false: Unhealthy.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Health")]
                [Validation(Required=false)]
                public bool? Health { get; set; }

                /// <summary>
                /// <para>The instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>alikafka_pre-cn-m7r1tzxxxxx</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The timestamp of the last alert. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1683270264</para>
                /// </summary>
                [NameInMap("LastAlarmTime")]
                [Validation(Required=false)]
                public long? LastAlarmTime { get; set; }

                /// <summary>
                /// <para>The risk level. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Critical.</description></item>
                /// <item><description>1: Important.</description></item>
                /// <item><description>2: Normal.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("LevelType")]
                [Validation(Required=false)]
                public long? LevelType { get; set; }

                /// <summary>
                /// <para>The modification timestamp. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1637719920000</para>
                /// </summary>
                [NameInMap("ModifiedTime")]
                [Validation(Required=false)]
                public long? ModifiedTime { get; set; }

                /// <summary>
                /// <para>The name of the risk item.</para>
                /// <remarks>
                /// <para>There are 24 types of names.</para>
                /// <list type="bullet">
                /// <item><description>Detailed descriptions are provided in the following sections.</description></item>
                /// </list>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>inputIo</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the user who owns the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0123123123xxx</para>
                /// </summary>
                [NameInMap("Owner")]
                [Validation(Required=false)]
                public string Owner { get; set; }

                /// <summary>
                /// <para>The infinitely nested structure. The system determines whether to nest another layer of report data based on the outer-layer fields.</para>
                /// </summary>
                [NameInMap("RelationList")]
                [Validation(Required=false)]
                public List<string> RelationList { get; set; }

                /// <summary>
                /// <para>The remediation suggestion.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The topics in the related issues have fragmented sending problems. Refer to References for optimization</para>
                /// </summary>
                [NameInMap("ReportTips")]
                [Validation(Required=false)]
                public string ReportTips { get; set; }

                /// <summary>
                /// <para>The report type of the risk item. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>topic: a specific topic that requires optimization.</description></item>
                /// <item><description>group: a specific group that requires optimization.</description></item>
                /// <item><description>doc: optimization is required based on the documentation.</description></item>
                /// <item><description>commonBuy: the returned risk item requires operations such as specification upgrade.</description></item>
                /// <item><description>mdsKey: follow the suggestions in ReportTips to fix the issue.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>doc</para>
                /// </summary>
                [NameInMap("ReportType")]
                [Validation(Required=false)]
                public string ReportType { get; set; }

                /// <summary>
                /// <para>The value of the report.</para>
                /// <remarks>
                /// <list type="bullet">
                /// <item><description>If ReportType is set to doc, ReportValue returns a document address. You can construct the link by replacing the returned ReportValue in the following URL: &lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/$%7BreportValue%7D.html">https://help.aliyun.com/document_detail/${reportValue}.html</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/document_detail/$%7BreportValue%7D.html">https://www.alibabacloud.com/help/document_detail/${reportValue}.html</a></description></item>
                /// <item><description>If ReportType is set to commonBuy, operations such as specification upgrade are required.</description></item>
                /// <item><description>If ReportType is set to topic, check the value of reportValue. The reportValue is the topic that has issues and requires fixing.</description></item>
                /// <item><description>If ReportType is set to group, check the value of reportValue. The reportValue is the group that has issues and requires fixing.</description></item>
                /// <item><description>If ReportType is set to mdsKey, follow the suggestions in ReportTips to fix the issue.</description></item>
                /// </list>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>test</para>
                /// </summary>
                [NameInMap("ReportValue")]
                [Validation(Required=false)]
                public string ReportValue { get; set; }

                /// <summary>
                /// <para>The status of the risk item, which indicates whether the risk item has been fixed. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Pending fix.</description></item>
                /// <item><description>-1: Ignored.</description></item>
                /// <item><description>1: Fixed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public long? Status { get; set; }

                /// <summary>
                /// <para>The type of the risk item.</para>
                /// <remarks>
                /// <para>There are 24 types of risk items.</para>
                /// <list type="bullet">
                /// <item><description>Detailed descriptions are provided in the following sections.</description></item>
                /// </list>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>inputIo</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The value calculated by the system.</para>
                /// <remarks>
                /// <para>If ReportType is set to doc, check both the relationList field and the value field. The value field returns a number that indicates how many topics or groups in the relationList field require optimization.</para>
                /// <list type="bullet">
                /// <item><description>If ReportType is set to commonBuy, compare the Value. The Value returns a percentage.</description></item>
                /// <item><description>If ReportType is set to topic, check the Value. The value is the topic that has issues and requires fixing.</description></item>
                /// <item><description>If ReportType is set to group, check the Value. The value is the group that has issues and requires fixing.</description></item>
                /// </list>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>44</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>operation success.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>06084011-E093-46F3-A51F-4B19A8AD****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
