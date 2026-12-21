// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSasApplicationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The application information.</para>
        /// </summary>
        [NameInMap("Applications")]
        [Validation(Required=false)]
        public List<DescribeSasApplicationsResponseBodyApplications> Applications { get; set; }
        public class DescribeSasApplicationsResponseBodyApplications : TeaModel {
            /// <summary>
            /// <para>The application configuration.</para>
            /// </summary>
            [NameInMap("ApplicationConfig")]
            [Validation(Required=false)]
            public DescribeSasApplicationsResponseBodyApplicationsApplicationConfig ApplicationConfig { get; set; }
            public class DescribeSasApplicationsResponseBodyApplicationsApplicationConfig : TeaModel {
                /// <summary>
                /// <para>The detection timeout period. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("CheckTimeout")]
                [Validation(Required=false)]
                public long? CheckTimeout { get; set; }

                /// <summary>
                /// <para>The check types.</para>
                /// </summary>
                [NameInMap("CheckTypes")]
                [Validation(Required=false)]
                public List<string> CheckTypes { get; set; }

                /// <summary>
                /// <para>Specifies whether to disable in-memory webshell detection. This parameter applies only to Java applications. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Disable detection.</description></item>
                /// <item><description>false: Enable detection.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("CloseMem")]
                [Validation(Required=false)]
                public bool? CloseMem { get; set; }

                /// <summary>
                /// <para>Specifies whether to disable in-memory webshell detection. This parameter applies only to Java applications. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Disable detection.</description></item>
                /// <item><description>false: Enable detection.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("CloseMemEnable")]
                [Validation(Required=false)]
                public string CloseMemEnable { get; set; }

                /// <summary>
                /// <para>Specifies whether to disable weakness detection. This parameter applies only to Java application groups. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Disable detection.</description></item>
                /// <item><description>false: Enable detection.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("CloseWeak")]
                [Validation(Required=false)]
                public bool? CloseWeak { get; set; }

                /// <summary>
                /// <para>Specifies whether to disable weakness detection. This parameter applies only to Java application groups. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Disable detection.</description></item>
                /// <item><description>false: Enable detection.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("CloseWeakEnable")]
                [Validation(Required=false)]
                public string CloseWeakEnable { get; set; }

                /// <summary>
                /// <para>The method used to determine the source IP address. A value of default indicates that the default request header configuration is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("CustomHeader")]
                [Validation(Required=false)]
                public string CustomHeader { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the Java RASP probe to detect the Dubbo protocol. This parameter applies only to Java applications. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("DubboEnable")]
                [Validation(Required=false)]
                public bool? DubboEnable { get; set; }

                /// <summary>
                /// <para>The maximum CPU usage ratio in the host or container environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>95</para>
                /// </summary>
                [NameInMap("MonitorCpuMax")]
                [Validation(Required=false)]
                public long? MonitorCpuMax { get; set; }

                /// <summary>
                /// <para>The runtime circuit breaking configuration switch. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("MonitorEnable")]
                [Validation(Required=false)]
                public bool? MonitorEnable { get; set; }

                /// <summary>
                /// <para>The lower limit of the remaining JVM heap memory that triggers runtime circuit breaking. Unit: MB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("MonitorJvmMemoryAvailableMin")]
                [Validation(Required=false)]
                public long? MonitorJvmMemoryAvailableMin { get; set; }

                /// <summary>
                /// <para>The maximum percentage of JVM memory usage to monitor. The value is an integer percentage. For example, 95 indicates 95%.</para>
                /// 
                /// <b>Example:</b>
                /// <para>98</para>
                /// </summary>
                [NameInMap("MonitorJvmMemoryPercentMax")]
                [Validation(Required=false)]
                public long? MonitorJvmMemoryPercentMax { get; set; }

                /// <summary>
                /// <para>The PHP multipart hardening switch. This parameter applies only to PHP application groups. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("MultipartHardening")]
                [Validation(Required=false)]
                public bool? MultipartHardening { get; set; }

                /// <summary>
                /// <para>The protection pattern. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>monitor: Monitoring.</description></item>
                /// <item><description>block: Blocking.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>block</para>
                /// </summary>
                [NameInMap("ProtectionMode")]
                [Validation(Required=false)]
                public string ProtectionMode { get; set; }

                /// <summary>
                /// <para>The protection status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("ProtectionSwitch")]
                [Validation(Required=false)]
                public bool? ProtectionSwitch { get; set; }

                /// <summary>
                /// <para>The ID of the mitigation policies group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>65792b190befc52f9e3b****</para>
                /// </summary>
                [NameInMap("RuleGroupId")]
                [Validation(Required=false)]
                public string RuleGroupId { get; set; }

                /// <summary>
                /// <para>The URL request timeout period. Unit: milliseconds. Default value: 200.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("URLCheckTimeout")]
                [Validation(Required=false)]
                public long? URLCheckTimeout { get; set; }

                /// <summary>
                /// <para>The intelligent whitelisting switch. After this feature is enabled, the large language model can automatically generate intelligent whitelists for alerts generated by the application group to assist in protection. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("WhitelistAISwitch")]
                [Validation(Required=false)]
                public bool? WhitelistAISwitch { get; set; }

            }

            /// <summary>
            /// <para>The application ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>67e280fb866f097cf07d****</para>
            /// </summary>
            [NameInMap("ApplicationId")]
            [Validation(Required=false)]
            public string ApplicationId { get; set; }

            /// <summary>
            /// <para>The name of the application group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PAIMON</para>
            /// </summary>
            [NameInMap("ApplicationName")]
            [Validation(Required=false)]
            public string ApplicationName { get; set; }

            /// <summary>
            /// <para>The remark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PHP application protection</para>
            /// </summary>
            [NameInMap("ApplicationNote")]
            [Validation(Required=false)]
            public string ApplicationNote { get; set; }

            /// <summary>
            /// <para>The application language.</para>
            /// 
            /// <b>Example:</b>
            /// <para>java</para>
            /// </summary>
            [NameInMap("RaspType")]
            [Validation(Required=false)]
            public string RaspType { get; set; }

        }

        /// <summary>
        /// <para>This parameter is not returned currently.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>This parameter is not returned currently.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50F8D79E-DE60-533E-892A-96D6C633D114</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of application groups that meet the query conditions. If a sort field is specified, TotalCount still returns the total number of matched application groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
