// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateProjectSecurityRequest : TeaModel {
        /// <summary>
        /// <para>The request body parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;usingAcl&quot;:true,
        ///   &quot;usingPolicy&quot;:true,
        ///   &quot;objectCreatorHasAccessPermission&quot;:true,
        ///   &quot;objectCreatorHasGrantPermission&quot;:true,
        ///   &quot;labelSecurity&quot;:true,
        ///   &quot;enableDownloadPrivilege&quot;:true,
        ///   &quot;projectProtection&quot;:
        ///   {
        ///   &quot;protected&quot;: true/false
        ///   &quot;exceptionPolicy&quot;:&quot;&quot;
        ///   },</para>
        /// <para>}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

    }

}
