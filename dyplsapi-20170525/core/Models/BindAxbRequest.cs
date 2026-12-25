// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class BindAxbRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the ASR model. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>7ee372834d2f4cc7ac0d0ab2d0ae1aac: General-Telephone-Mandarin Chinese model ID.</para>
        /// </description></item>
        /// <item><description><para>9b4afe3d224e4fa3bf963697113e2f77: General-Telephone-Cantonese model ID.</para>
        /// </description></item>
        /// <item><description><para>3655a6cb94764145a1f9a38a3c3b3b4b: General-Telephone-Regional Accent model ID.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>7ee372834d2f4cc7ac0d0ab2d0ae1aac</para>
        /// </summary>
        [NameInMap("ASRModelId")]
        [Validation(Required=false)]
        public string ASRModelId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Automatic Speech Recognition (ASR) feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: Disables the ASR feature. This is the default value.</description></item>
        /// <item><description><b>true</b>: Enables the ASR feature.</description></item>
        /// </list>
        /// <remarks>
        /// <para>After you enable this feature, speech in a call can be converted to text. You can obtain the text content along with the recording file. You can download the speech-to-text results in the call records. The text results are billed at CNY 0.060 per minute.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ASRStatus")]
        [Validation(Required=false)]
        public bool? ASRStatus { get; set; }

        /// <summary>
        /// <para>The number display logic in the binding relationship. Set the value to <b>1</b>, which indicates that both the caller and the callee see the intermediate Number X.</para>
        /// <remarks>
        /// <para>Due to carrier regulatory restrictions, the setting to display the real number during a call does not take effect.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CallDisplayType")]
        [Validation(Required=false)]
        public int? CallDisplayType { get; set; }

        /// <summary>
        /// <para>The status of the single call restriction. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CONTROL_AX_DISABLE</b>: Number A cannot call Number X.</description></item>
        /// <item><description><b>CONTROL_BX_DISABLE</b>: Number B cannot call Number X.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CONTROL_AX_DISABLE</para>
        /// </summary>
        [NameInMap("CallRestrict")]
        [Validation(Required=false)]
        public string CallRestrict { get; set; }

        /// <summary>
        /// <para>The ringback duration. Unit: seconds. Valid values: 5 to 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15</para>
        /// </summary>
        [NameInMap("CallTimeout")]
        [Validation(Required=false)]
        public int? CallTimeout { get; set; }

        /// <summary>
        /// <para>The Dual-Tone Multi-Frequency (DTMF) key configuration. This parameter is used when binding an AXB intermediate number. You can configure the following items:</para>
        /// <list type="bullet">
        /// <item><description>endCallIvrPhoneNo: The playback target, Number A or Number B.</description></item>
        /// <item><description>waitingDtmfTime: The maximum waiting duration after the first audio file is played. The maximum duration is 30 seconds.</description></item>
        /// <item><description>maxLoop  dtmf: The maximum number of times the first audio file is looped when the key press does not match. The maximum number of loops is 5.</description></item>
        /// <item><description>step1File: The name of the first audio file.</description></item>
        /// <item><description>step2File: The name of the second audio file.</description></item>
        /// <item><description>validKey: The valid key values. For example, 1,2 allows only two valid key values, separated by a comma (,).</description></item>
        /// <item><description>waitingEndCall: The carrier hang-up waiting duration. The maximum waiting duration is 10 seconds.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;endCallIvrPhoneNo&quot;:&quot;A&quot;,
        ///     &quot;waitingDtmfTime&quot;:10,
        ///     &quot;maxLoop&quot;:3,
        ///     &quot;step1File&quot;:&quot;62ab72f8-4750-4234-859e-e8d678c0cad3-flow_tts_test_1.wav&quot;,
        ///     &quot;step2File&quot;:&quot;62ab72f8-4750-4234-859e-e8d678c0cad3-flow_tts_test_2.wav&quot;,
        ///     &quot;validKey&quot;:&quot;1,2&quot;,
        ///     &quot;waitingEndCall&quot;:2
        /// }</para>
        /// </summary>
        [NameInMap("DtmfConfig")]
        [Validation(Required=false)]
        public string DtmfConfig { get; set; }

        /// <summary>
        /// <para>The specified city for selecting Number X.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If the specified number pool does not have a Number X in the specified city, or if the <b>ExpectCity</b> parameter is not specified, the system randomly assigns a number from another city in the specified number pool as Number X.</description></item>
        /// <item><description>If the Number X allocation mode is set to <b>strict match mode</b>, the system assigns a number from the city to which Number A belongs by default. If no number is available in that city, the binding fails. For more information about the number allocation mode, see <a href="https://www.alibabacloud.com/help/en/pnp/user-guide/manage-phone-number-pools#section-st9-xl1-l3c">Configure a number pool</a>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Beijing</para>
        /// </summary>
        [NameInMap("ExpectCity")]
        [Validation(Required=false)]
        public string ExpectCity { get; set; }

        /// <summary>
        /// <para>The expiration time of the number binding.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The expiration time must be at least 1 minute later than the current binding time, accurate to seconds.</description></item>
        /// <item><description>You can manually unbind the numbers at any time before the binding expires.</description></item>
        /// <item><description>If you unbind the numbers during an active call, the current call is not affected.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2021-09-05 12:00:00</para>
        /// </summary>
        [NameInMap("Expiration")]
        [Validation(Required=false)]
        public string Expiration { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the call recording feature. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Enables call recording.</description></item>
        /// <item><description><b>false</b>: Disables call recording. This is the default value.</description></item>
        /// </list>
        /// <remarks>
        /// <para>After you enable the call recording feature, you can play and download voice files in the call records. Recording files are billed at CNY 0.010 per minute.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsRecordingEnabled")]
        [Validation(Required=false)]
        public bool? IsRecordingEnabled { get; set; }

        /// <summary>
        /// <para>The external business extension field. This parameter is returned in the receipt message of the call record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abcdef</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        /// <summary>
        /// <para>The external business ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>34553330****</para>
        /// </summary>
        [NameInMap("OutOrderId")]
        [Validation(Required=false)]
        public string OutOrderId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>Number A of the AXB intermediate number.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Number A can be a <b>mobile phone number</b> or a <b>landline number</b>. For a landline number, include the area code without a hyphen between the area code and the landline number.</description></item>
        /// <item><description>If your business requires modifying a bound number, you can call the <a href="https://help.aliyun.com/document_detail/110253.html">UpdateSubscription</a> operation. You can bind or unbind numbers in the console, but modifying bound numbers is not supported in the console.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>139****0000</para>
        /// </summary>
        [NameInMap("PhoneNoA")]
        [Validation(Required=false)]
        public string PhoneNoA { get; set; }

        /// <summary>
        /// <para>Number B of the AXB intermediate number.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Number B can be a <b>mobile phone number</b> or a <b>landline number</b>. For a landline number, include the area code without a hyphen between the area code and the landline number.</description></item>
        /// <item><description>If your business requires modifying a bound number, you can call the <a href="https://help.aliyun.com/document_detail/110253.html">UpdateSubscription</a> operation. You can bind or unbind numbers in the console, but modifying bound numbers is not supported in the console.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>136****0000</para>
        /// </summary>
        [NameInMap("PhoneNoB")]
        [Validation(Required=false)]
        public string PhoneNoB { get; set; }

        /// <summary>
        /// <para>Number X of the AXB intermediate number.</para>
        /// <para>Number X is a <a href="https://dyplsnext.console.aliyun.com/numberbuy">private number that you have purchased</a> in the console.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you do not specify Number X, the system randomly selects a number from the specified number pool based on the <b>ExpectCity</b> parameter value as Number X.</description></item>
        /// <item><description>If the specified number pool does not have a Number X in the specified city, or if the <b>ExpectCity</b> parameter is not specified, the system randomly assigns a number from another city in the specified number pool as Number X.</description></item>
        /// <item><description>If the Number X allocation mode is set to <b>strict match mode</b>, the system assigns a number from the city to which Number A belongs by default. If no number is available in that city, the binding fails. For more information about the number allocation mode, see <a href="https://www.alibabacloud.com/help/en/pnp/user-guide/manage-phone-number-pools#section-st9-xl1-l3c">Configure a number pool</a>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>171****1893</para>
        /// </summary>
        [NameInMap("PhoneNoX")]
        [Validation(Required=false)]
        public string PhoneNoX { get; set; }

        /// <summary>
        /// <para>The key of the number pool.</para>
        /// <remarks>
        /// <para>You can obtain the <b>number pool key</b> on the <a href="https://dyplsnext.console.aliyun.com/number-pool">Number Pool Management</a> page in the Phone Number privacy protection console.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>FC10000016848****</para>
        /// </summary>
        [NameInMap("PoolKey")]
        [Validation(Required=false)]
        public string PoolKey { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The color ringtone configuration. After the AXB intermediate number is attached, this parameter specifies the enterprise color ringtone played when Number X is called. You must specify the <b>ringtone field</b> and the <b>color ringtone encoding</b> for this parameter.</para>
        /// <para><b>Ringtone fields</b>:</para>
        /// <list type="bullet">
        /// <item><description>AXBRing_A: The ringtone Settings before Number A calls Number X and the call is connected.</description></item>
        /// <item><description>AXBRing_B: The ringtone Settings before Number B calls Number X and the call is connected.</description></item>
        /// <item><description>AXBRing_A_PICKUP: The ringtone Settings after Number A calls Number X and the call is connected.</description></item>
        /// <item><description>AXBRing_B_PICKUP: The ringtone Settings after Number B calls Number X and the call is connected.</description></item>
        /// </list>
        /// <para><b>Color ringtone encoding</b>: You can obtain the enterprise color ringtone encoding on the <a href="https://dyplsnext.console.aliyun.com/number-pool/ringtone?resType=1">Enterprise Color Ringtone Management</a> page in the Phone Number privacy protection console.</para>
        /// <para><b>Example</b>: To set the ringtone before Number B calls Number X and the call is connected, enter &quot;AXBRing_B&quot;: &quot;1000****1&quot;.</para>
        /// <remarks>
        /// <para>The enterprise color ringtone configured at the attachment level takes precedence. If it is not configured or does not take effect, the color ringtone configured at the number pool level is used.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///       &quot;AXBRing_B&quot;: &quot;1000<b><b>1&quot;,
        ///       &quot;AXBRing_A&quot;: &quot;1000</b></b>1&quot;
        /// }</para>
        /// </summary>
        [NameInMap("RingConfig")]
        [Validation(Required=false)]
        public string RingConfig { get; set; }

    }

}
