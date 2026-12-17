// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListPluginSupportKernelStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of information about the kernels supported by the plugin.</para>
        /// </summary>
        [NameInMap("List")]
        [Validation(Required=false)]
        public List<ListPluginSupportKernelStatusResponseBodyList> List { get; set; }
        public class ListPluginSupportKernelStatusResponseBodyList : TeaModel {
            /// <summary>
            /// <para>The name of the plugin type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>alihips</b>: Executes the virus and trojan protection feature.</description></item>
            /// <item><description><b>alisecguard</b>: Executes the attack prevention feature.</description></item>
            /// <item><description><b>alinet</b>: Protects servers against network-side attacks.</description></item>
            /// <item><description><b>aliwebguard</b>: Executes the file tamper-proofing feature.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>alihips</para>
            /// </summary>
            [NameInMap("PluginName")]
            [Validation(Required=false)]
            public string PluginName { get; set; }

            /// <summary>
            /// <para>Indicates whether the plugin is supported. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Supported.</description></item>
            /// <item><description><b>false</b>: Not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Support")]
            [Validation(Required=false)]
            public bool? Support { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>F8B6F758-BCD4-597A-8A2C-DA5A552C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
