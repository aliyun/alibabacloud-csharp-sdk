// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class ListTlsInspectRulesRequest : TeaModel {
        /// <summary>
        /// <para>The association status of the firewall for the TLS inspection policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>associated</b>: Associated.</description></item>
        /// <item><description><b>unassociated</b>: Unassociated.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>associated</para>
        /// </summary>
        [NameInMap("AssociationStatus")]
        [Validation(Required=false)]
        public string AssociationStatus { get; set; }

        /// <summary>
        /// <para>The page number for the paging query. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The TLS inspection mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>offload</b>: TLS offload decryption inspection (default).</description></item>
        /// <item><description><b>certOnly</b>: Certificate inspection only. Service traffic is not decrypted.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>offload</para>
        /// </summary>
        [NameInMap("InspectMode")]
        [Validation(Required=false)]
        public string InspectMode { get; set; }

        /// <summary>
        /// <para>The settings for the number of entries to return per page in a paging query.</para>
        /// <para>Default value: 20, which indicates 20 entries per page. Maximum value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The source address for TLS inspection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.3.*</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The description of the TLS inspection policy. The description can be up to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Description1</para>
        /// </summary>
        [NameInMap("TlsInspectRuleDescription")]
        [Validation(Required=false)]
        public string TlsInspectRuleDescription { get; set; }

        /// <summary>
        /// <para>The ID of the TLS inspection policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tir-ed0db721f*****ab262</para>
        /// </summary>
        [NameInMap("TlsInspectRuleId")]
        [Validation(Required=false)]
        public string TlsInspectRuleId { get; set; }

        /// <summary>
        /// <para>Policy Name of the TLS inspection policy. Policy Name can be up to 256 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Name1</para>
        /// </summary>
        [NameInMap("TlsInspectRuleName")]
        [Validation(Required=false)]
        public string TlsInspectRuleName { get; set; }

        /// <summary>
        /// <para>The status of the TLS inspection policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: Enabled.</description></item>
        /// <item><description><b>disabled</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("TlsInspectRuleStatus")]
        [Validation(Required=false)]
        public string TlsInspectRuleStatus { get; set; }

        /// <summary>
        /// <para>The ID of the TLS inspection scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tis-861a86c******82d4</para>
        /// </summary>
        [NameInMap("TlsInspectScopeId")]
        [Validation(Required=false)]
        public string TlsInspectScopeId { get; set; }

    }

}
