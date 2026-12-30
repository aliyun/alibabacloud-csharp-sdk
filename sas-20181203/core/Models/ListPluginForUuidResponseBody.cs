// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListPluginForUuidResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of plug-in information.</para>
        /// </summary>
        [NameInMap("AegisUuidTargetPluginConfigList")]
        [Validation(Required=false)]
        public List<ListPluginForUuidResponseBodyAegisUuidTargetPluginConfigList> AegisUuidTargetPluginConfigList { get; set; }
        public class ListPluginForUuidResponseBodyAegisUuidTargetPluginConfigList : TeaModel {
            /// <summary>
            /// <para>The list of plug-in configuration information.</para>
            /// </summary>
            [NameInMap("AegisSuspiciousConfigList")]
            [Validation(Required=false)]
            public List<ListPluginForUuidResponseBodyAegisUuidTargetPluginConfigListAegisSuspiciousConfigList> AegisSuspiciousConfigList { get; set; }
            public class ListPluginForUuidResponseBodyAegisUuidTargetPluginConfigListAegisSuspiciousConfigList : TeaModel {
                /// <summary>
                /// <para>Indicates whether the plug-in is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Enabled.</description></item>
                /// <item><description><b>false</b>: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Config")]
                [Validation(Required=false)]
                public bool? Config { get; set; }

                /// <summary>
                /// <para>The authorization and binding information of the plug-in. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>authorized</b>: Authorized.</description></item>
                /// <item><description><b>unauthorized</b>: Unauthorized.</description></item>
                /// <item><description><b>unbind</b>: Unbound.</description></item>
                /// <item><description><b>nonsupport</b>: Not supported.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>authorized</para>
                /// </summary>
                [NameInMap("Msg")]
                [Validation(Required=false)]
                public string Msg { get; set; }

                /// <summary>
                /// <para>Indicates whether the configuration is global. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Yes.</description></item>
                /// <item><description><b>false</b>: No.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("OverallConfig")]
                [Validation(Required=false)]
                public bool? OverallConfig { get; set; }

                /// <summary>
                /// <para>The name of the plugin type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>alihips</b>: Executes virus and trojan protection features.</description></item>
                /// <item><description><b>alisecguard</b>: Executes attack prevention features.</description></item>
                /// <item><description><b>alinet</b>: Defends against network-side attacks on the server.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>alisecguard</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The runtime mode last reported by the plug-in. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: eBPF mode.</description></item>
            /// <item><description><b>0</b>: Kernel driver mode.</description></item>
            /// </list>
            /// <para>If this field is not returned, the runtime mode has not been reported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IsEbpf")]
            [Validation(Required=false)]
            public int? IsEbpf { get; set; }

            /// <summary>
            /// <para>The installation code of the plug-in instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>k5O5nd</para>
            /// </summary>
            [NameInMap("PluginInstallCode")]
            [Validation(Required=false)]
            public string PluginInstallCode { get; set; }

            /// <summary>
            /// <para>The name of the plugin type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>alihips</b>: Executes virus and trojan protection features.</description></item>
            /// <item><description><b>alisecguard</b>: Executes attack prevention features.</description></item>
            /// <item><description><b>alinet</b>: Defends against network-side attacks on the server.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>alisecguard</para>
            /// </summary>
            [NameInMap("PluginName")]
            [Validation(Required=false)]
            public string PluginName { get; set; }

            /// <summary>
            /// <para>Indicates whether the plug-in is installed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Installed.</description></item>
            /// <item><description><b>false</b>: Not installed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PluginOnlineInstalled")]
            [Validation(Required=false)]
            public bool? PluginOnlineInstalled { get; set; }

            /// <summary>
            /// <para>Indicates whether the plug-in is online. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Online.</description></item>
            /// <item><description><b>false</b>: Offline.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PluginOnlineStatus")]
            [Validation(Required=false)]
            public bool? PluginOnlineStatus { get; set; }

            /// <summary>
            /// <para>The plug-in version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00_10</para>
            /// </summary>
            [NameInMap("PluginVersion")]
            [Validation(Required=false)]
            public string PluginVersion { get; set; }

        }

        /// <summary>
        /// <para>The result code. A value of <b>200</b> indicates success, while any other value indicates failure. You can use this field to determine the cause of the failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The detailed information about the error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot and locate issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7E0618A9-D5EF-4220-9471-C42B5E92719F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
