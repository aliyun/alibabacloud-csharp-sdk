// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyDeleteVulWhitelistRequest : TeaModel {
        /// <summary>
        /// <para>The vulnerability whitelist entries to remove. The value of this parameter is in JSON format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;[{&quot;Type&quot;:&quot;sys&quot;,&quot;TargetInfo&quot;:&quot;{&quot;type&quot;:&quot;GroupId&quot;,&quot;uuids&quot;:[],&quot;groupIds&quot;:[9273980]}&quot;,&quot;AliasName&quot;:&quot;2021-09 Servicing Stack Update for Windows Server 2016 for x64-based Systems (KB5005698)&quot;,&quot;Id&quot;:2351979,&quot;Reason&quot;:&quot;c&quot;,&quot;Name&quot;:&quot;5005698&quot;,&quot;id&quot;:2}]&quot;</para>
        /// </summary>
        [NameInMap("Whitelist")]
        [Validation(Required=false)]
        public string Whitelist { get; set; }

    }

}
