// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class CreateAnalyzerRequest : TeaModel {
        /// <summary>
        /// <para>The name of the Analyzer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MyAnalyzer</para>
        /// </summary>
        [NameInMap("AnalyzerName")]
        [Validation(Required=false)]
        public string AnalyzerName { get; set; }

        /// <summary>
        /// <para>The configuration information of the Analyzer instance.</para>
        /// </summary>
        [NameInMap("Configuration")]
        [Validation(Required=false)]
        public CreateAnalyzerRequestConfiguration Configuration { get; set; }
        public class CreateAnalyzerRequestConfiguration : TeaModel {
            /// <summary>
            /// <para>The configuration information for the OverPrivileged type.</para>
            /// </summary>
            [NameInMap("OverPrivilegedConfiguration")]
            [Validation(Required=false)]
            public CreateAnalyzerRequestConfigurationOverPrivilegedConfiguration OverPrivilegedConfiguration { get; set; }
            public class CreateAnalyzerRequestConfigurationOverPrivilegedConfiguration : TeaModel {
                /// <summary>
                /// <para>The dormant storage period. Default value: 90 days. Valid values: 1 to 365 days.</para>
                /// 
                /// <b>Example:</b>
                /// <para>90</para>
                /// </summary>
                [NameInMap("UnusedAccessAge")]
                [Validation(Required=false)]
                public int? UnusedAccessAge { get; set; }

            }

        }

        /// <summary>
        /// <para>The scan scope of the Analyzer. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Account: account</description></item>
        /// <item><description>ResourceDirectory: resource directory</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Account</para>
        /// </summary>
        [NameInMap("Scope")]
        [Validation(Required=false)]
        public string Scope { get; set; }

        /// <summary>
        /// <para>The type of the Analyzer. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ExternalAccess: external access</description></item>
        /// <item><description>OverPrivileged: over-privileged access</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ExternalAccess</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
