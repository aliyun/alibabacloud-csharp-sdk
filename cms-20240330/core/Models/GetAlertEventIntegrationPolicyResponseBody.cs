// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetAlertEventIntegrationPolicyResponseBody : TeaModel {
        /// <summary>
        /// <para>The integration object.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;alertEventIntegrationPolicyId&quot;: &quot;123123123123123123123&quot;,
        ///     &quot;alertEventIntegrationPolicyName&quot;: &quot;My History&quot;,
        ///     &quot;createTime&quot;: 1749451889000,
        ///     &quot;defaultIntegrationRule&quot;: false,
        ///     &quot;description&quot;: &quot;This is a note&quot;,
        ///     &quot;enabled&quot;: true,
        ///     &quot;token&quot;: &quot;10-123123123123&quot;,
        ///     &quot;transformerSetting&quot;: [
        ///       {
        ///         &quot;source&quot;: &quot;data.subject&quot;,
        ///         &quot;target&quot;: &quot;SUBJECT&quot;,
        ///         &quot;type&quot;: &quot;SET_FIELD&quot;
        ///       },
        ///       {
        ///         &quot;source&quot;: &quot;data.severity&quot;,
        ///         &quot;target&quot;: &quot;SEVERITY&quot;,
        ///         &quot;type&quot;: &quot;SET_FIELD&quot;
        ///       },
        ///       {
        ///         &quot;source&quot;: &quot;data.startAlarmTime&quot;,
        ///         &quot;target&quot;: &quot;TIME&quot;,
        ///         &quot;type&quot;: &quot;SET_FIELD&quot;
        ///       },
        ///       {
        ///         &quot;source&quot;: &quot;data.source&quot;,
        ///         &quot;target&quot;: &quot;SOURCE&quot;,
        ///         &quot;type&quot;: &quot;SET_FIELD&quot;
        ///       },
        ///       {
        ///         &quot;source&quot;: &quot;data.status&quot;,
        ///         &quot;target&quot;: &quot;STATUS&quot;,
        ///         &quot;type&quot;: &quot;SET_FIELD&quot;
        ///       },
        ///       {
        ///         &quot;labelKey&quot;: &quot;mylables&quot;,
        ///         &quot;target&quot;: &quot;LABELS&quot;,
        ///         &quot;type&quot;: &quot;SET_FIELD&quot;,
        ///         &quot;value&quot;: &quot;mytest001&quot;
        ///       },
        ///       {
        ///         &quot;labelKey&quot;: &quot;tags&quot;,
        ///         &quot;source&quot;: &quot;data.resource.tags&quot;,
        ///         &quot;target&quot;: &quot;RESOURCE_TAGS&quot;,
        ///         &quot;type&quot;: &quot;SET_FIELD&quot;
        ///       }
        ///     ],
        ///     &quot;type&quot;: &quot;ALERT_CUSTOM&quot;,
        ///     &quot;updateTime&quot;: 1749611870000
        ///   }</para>
        /// </summary>
        [NameInMap("alertEventIntegrationPolicy")]
        [Validation(Required=false)]
        public AlertEventIntegrationPolicyForView AlertEventIntegrationPolicy { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>0B9377D9-C56B-5C2E-A8A4-A01D6CC3F4B8</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
