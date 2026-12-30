// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OutboundBot20251111.Models
{
    public class BridgeTrialWebCallRequest : TeaModel {
        /// <summary>
        /// <para>The callee information used for display and association in web calls. This is not equivalent to the actual outbound callee phone number. If this parameter is not provided or is empty, the current web call implementation uses the caller identifier as the callee display information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>web-callee-001</para>
        /// </summary>
        [NameInMap("Callee")]
        [Validation(Required=false)]
        public string Callee { get; set; }

        /// <summary>
        /// <para>The caller information used for display and association in web calls. This is not equivalent to the actual outbound caller phone number. If this parameter is not provided or is empty, the current web call implementation uses the caller identifier as the caller display information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>web-user-001</para>
        /// </summary>
        [NameInMap("Caller")]
        [Validation(Required=false)]
        public string Caller { get; set; }

        /// <summary>
        /// <para>The ID of the client device that initiates the web voice call or receives data channel events. The same DeviceId must be used when the same client obtains data channel credentials and initiates a call. The example is only a business device identifier, not a real credential assigned by the platform.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("DeviceId")]
        [Validation(Required=false)]
        public string DeviceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the draft version. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Uses the draft version.</description></item>
        /// <item><description>false: Uses the published version.
        /// This is not a scenario publishing operation. Ensure that the selected scenario version exists before the call.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DraftVersion")]
        [Validation(Required=false)]
        public bool? DraftVersion { get; set; }

        /// <summary>
        /// <para>The instance identity of the associated product. You must use an instance that the invoker has access to and that actually exists. The instance must be consistent with the instance to which the scenario, channel, and session belong. The maximum length is subject to the current POP parameter definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance-example-001</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The audio sampling rate for web voice, in Hz. The backend default is 8000. This value must match the client audio and gateway capabilities. The current API code does not define a complete list of allowed values, and other sampling rates are not written as guaranteed supported enums.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8000</para>
        /// </summary>
        [NameInMap("SampleRate")]
        [Validation(Required=false)]
        public int? SampleRate { get; set; }

        /// <summary>
        /// <para>The ID of the dialog scenario under the instance. Specify an existing scenario. Subsequent dialog and end requests for the same text session must use the scenario specified when the session is started.</para>
        /// 
        /// <b>Example:</b>
        /// <para>script-example-001</para>
        /// </summary>
        [NameInMap("ScriptId")]
        [Validation(Required=false)]
        public string ScriptId { get; set; }

        /// <summary>
        /// <para>The attached data string passed to the call link. Use the key=value format. Separate multiple key-value pairs with semicolons. Do not use JSON. For example, the web call service can read the callee information from the Callee key. The example number is a placeholder value. Specify actual values based on access conventions. Do not overwrite internal tags that do not belong to the business custom scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Callee=057100000000</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>The timeout period for waiting for a call to be connected, in seconds. If the call is not connected within this period, it is actively hung up. The backend default is 60 seconds. This is not the maximum duration of a connected call. The current request object does not declare additional upper and lower limits, and unverified value ranges are not added to the documentation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("TimeoutSeconds")]
        [Validation(Required=false)]
        public int? TimeoutSeconds { get; set; }

        /// <summary>
        /// <para>The visitor token obtained from the trial link. It is used to locate the trial channel and verify access permissions and validity period. The token is generated by the channel service and must not be constructed manually. It cannot be empty and must be within the validity period. The example is a placeholder value that cannot be used for authentication. Do not disclose real tokens to unauthorized personnel.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-visitor-token</para>
        /// </summary>
        [NameInMap("VisitorToken")]
        [Validation(Required=false)]
        public string VisitorToken { get; set; }

    }

}
