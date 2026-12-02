// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeVersionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BD65C0AD-D3C6-48D3-8D93-38D2015C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The information about the available ASM versions.</para>
        /// </summary>
        [NameInMap("VersionInfo")]
        [Validation(Required=false)]
        public List<DescribeVersionsResponseBodyVersionInfo> VersionInfo { get; set; }
        public class DescribeVersionsResponseBodyVersionInfo : TeaModel {
            /// <summary>
            /// <para>The edition of the ASM instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><c>Default</c>: ASM Standard Edition</para>
            /// </description></item>
            /// <item><description><para><c>Pro</c>: ASM Professional Edition</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Default</para>
            /// </summary>
            [NameInMap("Edition")]
            [Validation(Required=false)]
            public string Edition { get; set; }

            /// <summary>
            /// <para>A list of available ASM versions for the specified edition.</para>
            /// </summary>
            [NameInMap("Versions")]
            [Validation(Required=false)]
            public List<string> Versions { get; set; }

        }

    }

}
