// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAutoFixConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code. A value of <b>200</b> indicates success, whereas any other value indicates failure. You can use this field to identify the cause of the failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The automatic fix configuration information.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeAutoFixConfigResponseBodyData Data { get; set; }
        public class DescribeAutoFixConfigResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Specifies whether to fix all vulnerabilities. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: no. Only the vulnerabilities specified by Rules are fixed.</description></item>
            /// <item><description><b>1</b>: yes.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AllRule")]
            [Validation(Required=false)]
            public int? AllRule { get; set; }

            /// <summary>
            /// <para>Specifies whether the configuration applies to all assets. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: no. The configuration applies only to the assets specified by Uuids.</description></item>
            /// <item><description><b>1</b>: yes.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AllUuid")]
            [Validation(Required=false)]
            public int? AllUuid { get; set; }

            /// <summary>
            /// <para>The ID of the automatic fix configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("ConfigId")]
            [Validation(Required=false)]
            public string ConfigId { get; set; }

            /// <summary>
            /// <para>Specifies whether the automatic fix configuration is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled</description></item>
            /// <item><description><b>1</b>: enabled</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Enable")]
            [Validation(Required=false)]
            public int? Enable { get; set; }

            /// <summary>
            /// <para>The interval of the fix cycle. This parameter is used together with PeriodUnit. Default value: 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("FixInterval")]
            [Validation(Required=false)]
            public int? FixInterval { get; set; }

            /// <summary>
            /// <para>The priority levels of the vulnerabilities to be fixed. Separate multiple levels with commas (,). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>asap</b>: high</description></item>
            /// <item><description><b>later</b>: medium</description></item>
            /// <item><description><b>nntf</b>: low</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>asap,later,nntf</para>
            /// </summary>
            [NameInMap("Necessity")]
            [Validation(Required=false)]
            public string Necessity { get; set; }

            /// <summary>
            /// <para>Specifies whether to create a snapshot before fixing. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: no</description></item>
            /// <item><description><b>1</b>: yes</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("NeedSnapshot")]
            [Validation(Required=false)]
            public int? NeedSnapshot { get; set; }

            /// <summary>
            /// <para>The unit of the fix cycle. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>day</b>: day</description></item>
            /// <item><description><b>week</b>: week
            /// Default value: <b>day</b>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>day</para>
            /// </summary>
            [NameInMap("PeriodUnit")]
            [Validation(Required=false)]
            public string PeriodUnit { get; set; }

            /// <summary>
            /// <para>The list of vulnerability rules for automatic fixing.</para>
            /// </summary>
            [NameInMap("Rules")]
            [Validation(Required=false)]
            public List<DescribeAutoFixConfigResponseBodyDataRules> Rules { get; set; }
            public class DescribeAutoFixConfigResponseBodyDataRules : TeaModel {
                /// <summary>
                /// <para>The vulnerability alias.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RHSA-2022:0274-Important: polkit pkexec Local Privilege Escalation Vulnerability(CVE-2021-4034)</para>
                /// </summary>
                [NameInMap("AliasName")]
                [Validation(Required=false)]
                public string AliasName { get; set; }

                /// <summary>
                /// <para>The vulnerability name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>anolisos:8.4:ANSA-2022:0001</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The vulnerability type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>cve</b>: Linux software vulnerability</description></item>
                /// <item><description><b>sys</b>: Windows system vulnerability</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>cve</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The name of the snapshot created during the fix operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sas_fix_2024-12-04</para>
            /// </summary>
            [NameInMap("SnapshotName")]
            [Validation(Required=false)]
            public string SnapshotName { get; set; }

            /// <summary>
            /// <para>The retention period in days for the snapshot created before fixing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("SnapshotTime")]
            [Validation(Required=false)]
            public int? SnapshotTime { get; set; }

            /// <summary>
            /// <para>The start time of the automatic fix task. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1657244824669</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public long? StartTime { get; set; }

            /// <summary>
            /// <para>The end hour of the daily execution window for the fix task. Valid values: 0 to 24. Default value: 24.</para>
            /// 
            /// <b>Example:</b>
            /// <para>24</para>
            /// </summary>
            [NameInMap("TargetEndTime")]
            [Validation(Required=false)]
            public int? TargetEndTime { get; set; }

            /// <summary>
            /// <para>The start hour of the daily execution window for the fix task. Valid values: 0 to 24. Default value: 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TargetStartTime")]
            [Validation(Required=false)]
            public int? TargetStartTime { get; set; }

            /// <summary>
            /// <para>The type of the automatic fix task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>cron</b>: periodic task</description></item>
            /// <item><description><b>once</b>: one-time task</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cron</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The list of UUIDs of the assets to which the configuration applies.</para>
            /// </summary>
            [NameInMap("Uuids")]
            [Validation(Required=false)]
            public List<string> Uuids { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3B3F3A90-46A5-4023-A2D8-D68B14262F96</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The API call succeeded.</description></item>
        /// <item><description><b>false</b>: The API call failed.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
