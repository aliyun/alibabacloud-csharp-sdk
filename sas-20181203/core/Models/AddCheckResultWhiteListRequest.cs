// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class AddCheckResultWhiteListRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the check items.</para>
        /// <remarks>
        /// <para>Call the <a href="~~ListCheckResult~~">ListCheckResult</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("CheckIds")]
        [Validation(Required=false)]
        public List<long?> CheckIds { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. Different requests must use different tokens. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>02fb3da4-130e-11e9-8e44-0016e04115b</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to only precheck the request. A value of true indicates that only the request is checked and no actual operation is performed. A value of false indicates that the request is normally executed. Default value: false.</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The end time when the whitelist takes effect. The value is a UNIX timestamp in milliseconds. This parameter is required when EffectType is set to CUSTOM, and the value must be greater than or equal to the value of EffectStartTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1774915200000</para>
        /// </summary>
        [NameInMap("EffectEndTime")]
        [Validation(Required=false)]
        public long? EffectEndTime { get; set; }

        /// <summary>
        /// <para>The start time when the whitelist takes effect. The value is a UNIX timestamp in milliseconds. This parameter is required when EffectType is set to CUSTOM.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767225600000</para>
        /// </summary>
        [NameInMap("EffectStartTime")]
        [Validation(Required=false)]
        public long? EffectStartTime { get; set; }

        /// <summary>
        /// <para>The effective mode of the whitelist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PERMANENT</para>
        /// </summary>
        [NameInMap("EffectType")]
        [Validation(Required=false)]
        public string EffectType { get; set; }

        /// <summary>
        /// <para>The instance IDs of the cloud service instances to be added to the whitelist. Separate multiple instance IDs with commas (,).</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public List<string> InstanceIds { get; set; }

        /// <summary>
        /// <para>The remark. The maximum size is 65,535 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample remark for whitelisting</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The ID is an Alibaba Cloud account ID.</para>
        /// <remarks>
        /// <para>Invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The rule type. Default value: <b>WHITE</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>WHITE</b>: Adds the check items to the whitelist.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>WHITE</para>
        /// </summary>
        [NameInMap("RuleType")]
        [Validation(Required=false)]
        public string RuleType { get; set; }

    }

}
