// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class AssumeRoleChain : TeaModel {
        /// <summary>
        /// <para>The list of authorization links.</para>
        /// </summary>
        [NameInMap("Chain")]
        [Validation(Required=false)]
        public List<AssumeRoleChainNode> Chain { get; set; }

        /// <summary>
        /// <para>The authorization policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;Statement&quot;: [
        ///     {
        ///       &quot;Action&quot;: &quot;oss:<em>&quot;,
        ///       &quot;Effect&quot;: &quot;Allow&quot;,
        ///       &quot;Resource&quot;: &quot;</em>&quot;
        ///     }
        ///   ],
        ///   &quot;Version&quot;: &quot;1&quot;
        /// }</para>
        /// </summary>
        [NameInMap("Policy")]
        [Validation(Required=false)]
        public string Policy { get; set; }

    }

}
