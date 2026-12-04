// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VoiceNavigator20180612.Models
{
    public class DescribeInstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>The capability type of the instance.<br>Valid values:<br>- DEFAULT: All capabilities.<br>- VOICE_ONLY: Voice capabilities only, excluding dialog intervention.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VOICE_ONLY</para>
        /// </summary>
        [NameInMap("AbilityType")]
        [Validation(Required=false)]
        public string AbilityType { get; set; }

        /// <summary>
        /// <para>The list of applicable operations.</para>
        /// </summary>
        [NameInMap("ApplicableOperations")]
        [Validation(Required=false)]
        public List<string> ApplicableOperations { get; set; }

        /// <summary>
        /// <para>The instance concurrency.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Concurrency")]
        [Validation(Required=false)]
        public long? Concurrency { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Description of the navigation test instance</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cd6fc91bc13445c2af7f2e3e31418520</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The configured concurrency upper limit of the navigation instance. This value equals the sum of the guaranteed concurrency, valid subscribed shared concurrency, and valid hybrid shared concurrency, and does not represent the real-time remaining concurrency. A value of -1 is returned when the parent concurrency configuration is insufficient to cover the configured guaranteed concurrency.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxAvailableConcurrency")]
        [Validation(Required=false)]
        public long? MaxAvailableConcurrency { get; set; }

        /// <summary>
        /// <para>The update time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1683216000000</para>
        /// </summary>
        [NameInMap("ModifyTime")]
        [Validation(Required=false)]
        public long? ModifyTime { get; set; }

        /// <summary>
        /// <para>The updater.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2508711*******</para>
        /// </summary>
        [NameInMap("ModifyUserName")]
        [Validation(Required=false)]
        public string ModifyUserName { get; set; }

        /// <summary>
        /// <para>The instance name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Navigation test instance</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The natural language understanding (NLU) service parameters, represented as a JSON object string. The specific content corresponds to the service type used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;agentId&quot;:&quot;3041140&quot;,&quot;agentLlm&quot;:&quot;true&quot;,&quot;isCCCAgent&quot;:&quot;false&quot;,&quot;agentKey&quot;:&quot;cc57558e0186d57c3911fd9c6d67effd&quot;}</para>
        /// </summary>
        [NameInMap("NluServiceParamsJson")]
        [Validation(Required=false)]
        public string NluServiceParamsJson { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>790B5EA3-D251-1666-B1E0-4D1F4B33A592</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Specifies whether the navigation instance is allowed to use the subscribed shared concurrency of the associated Cloud Call Center instance. Valid values: true: Allowed. false: Not allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SharedConcurrencyEnabled")]
        [Validation(Required=false)]
        public bool? SharedConcurrencyEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether the navigation instance is allowed to use hybrid billing shared concurrency. A value of true is returned only when the tenant uses the hybrid billing mode and both the associated Cloud Call Center instance and the navigation instance have hybrid sharing enabled. Otherwise, false is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SharedHybridConcurrencyEnabled")]
        [Validation(Required=false)]
        public bool? SharedHybridConcurrencyEnabled { get; set; }

        /// <summary>
        /// <para>The status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Published</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the associated source instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-llm-test</para>
        /// </summary>
        [NameInMap("UnionInstanceId")]
        [Validation(Required=false)]
        public string UnionInstanceId { get; set; }

        /// <summary>
        /// <para>The source of the associated instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CCC</para>
        /// </summary>
        [NameInMap("UnionSource")]
        [Validation(Required=false)]
        public string UnionSource { get; set; }

    }

}
