// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyVulConfigRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use different tokens for different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>02fb3da4-130e-11e9-8e44-0016e04115b</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable or disable vulnerability detection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>on</b>: Enables vulnerability detection.</description></item>
        /// <item><description><b>off</b>: Disables vulnerability detection.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If the type is real risk, valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>real</b>: Real-risk vulnerabilities.</description></item>
        /// <item><description><b>all</b>: All vulnerabilities.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>on</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Performs only a dry run and does not perform the actual operation.</description></item>
        /// <item><description>false: Performs the actual operation.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public string ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of vulnerability to modify. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cve</b>: Linux vulnerability.</description></item>
        /// <item><description><b>sys</b>: Windows vulnerability.</description></item>
        /// <item><description><b>cms</b>: Web-CMS vulnerability.</description></item>
        /// <item><description><b>emg</b>: Emergency vulnerability.</description></item>
        /// <item><description><b>app</b>: Application vulnerability.</description></item>
        /// <item><description><b>yum</b>: YUM/APT source configuration.</description></item>
        /// <item><description><b>scanMode</b>: Real risk.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cve</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
