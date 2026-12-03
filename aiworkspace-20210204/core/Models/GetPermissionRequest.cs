// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIWorkSpace20210204.Models
{
    public class GetPermissionRequest : TeaModel {
        /// <summary>
        /// <para>The access type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PUBLIC: All members of the current workspace can access the instance.</description></item>
        /// <item><description>PRIVATE: Only the creator can access the instance.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("Accessibility")]
        [Validation(Required=false)]
        public string Accessibility { get; set; }

        /// <summary>
        /// <para>The AccessKey ID of the caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STS.7kSgAcasuEWQ5FsaoxZXiO0****gSLCA7kSgAcA6UEWQJFsAOX7xIO</para>
        /// </summary>
        [NameInMap("CallerAccessKeyId")]
        [Validation(Required=false)]
        public string CallerAccessKeyId { get; set; }

        /// <summary>
        /// <para>The security token of the caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BN******=</para>
        /// </summary>
        [NameInMap("CallerSecurityToken")]
        [Validation(Required=false)]
        public string CallerSecurityToken { get; set; }

        /// <summary>
        /// <para>The type of the caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub</para>
        /// </summary>
        [NameInMap("CallerType")]
        [Validation(Required=false)]
        public string CallerType { get; set; }

        /// <summary>
        /// <para>The user ID of the caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>175820559832225071</para>
        /// </summary>
        [NameInMap("CallerUid")]
        [Validation(Required=false)]
        public string CallerUid { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account UID of the creator of the workspace permission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>17915******4216</para>
        /// </summary>
        [NameInMap("Creator")]
        [Validation(Required=false)]
        public string Creator { get; set; }

        /// <summary>
        /// <para>The labels.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Key&quot;: &quot;system.chipType&quot;,&quot;Value&quot;: &quot;GPU&quot;}</para>
        /// </summary>
        [NameInMap("Labels")]
        [Validation(Required=false)]
        public Dictionary<string, object> Labels { get; set; }

        /// <summary>
        /// <para>The optional configurations. Separate multiple configurations with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ResourceEmpty: The resource is empty. If Resource is not set, it is empty.</description></item>
        /// <item><description>DisableRam: RAM checks are not performed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ResourceEmpty,DisableRam</para>
        /// </summary>
        [NameInMap("Option")]
        [Validation(Required=false)]
        public string Option { get; set; }

        /// <summary>
        /// <para>The resource.</para>
        /// 
        /// <b>Example:</b>
        /// <para>job/dlc-ksd******s12</para>
        /// </summary>
        [NameInMap("Resource")]
        [Validation(Required=false)]
        public string Resource { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
