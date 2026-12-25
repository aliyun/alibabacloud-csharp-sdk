// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class BindAxnRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the ASR model. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>7ee372834d2f4cc7ac0d0ab2d0ae1aac: the ID of the general-telephone-Mandarin Chinese model.</para>
        /// </description></item>
        /// <item><description><para>9b4afe3d224e4fa3bf963697113e2f77: the ID of the general-telephone-Cantonese model.</para>
        /// </description></item>
        /// <item><description><para>3655a6cb94764145a1f9a38a3c3b3b4b: the ID of the general-telephone-regional accent model.</para>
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
        /// <para>The Automatic Speech Recognition (ASR) status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: disables ASR. This is the default value.</description></item>
        /// <item><description><b>true</b>: enables ASR.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ASRStatus")]
        [Validation(Required=false)]
        public bool? ASRStatus { get; set; }

        /// <summary>
        /// <para>The number display logic in the binding relationship. Fixed value: <b>1</b> (both the caller and the callee see the intermediate Number X).</para>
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
        /// <para>The status of the single-call restriction. Valid values:</para>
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
        /// <para>The ringing duration. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("CallTimeout")]
        [Validation(Required=false)]
        public int? CallTimeout { get; set; }

        /// <summary>
        /// <para>The city specified for selecting Number X.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If no available numbers in the specified city exist in the current number pool, or if this parameter is not specified, a number from another city is randomly assigned from the current number pool as Number X.</description></item>
        /// <item><description>If the <b>Number X allocation mode</b> is set to <b>Strict match mode</b> and no eligible numbers exist, the system returns an allocation error.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Shanghai</para>
        /// </summary>
        [NameInMap("ExpectCity")]
        [Validation(Required=false)]
        public string ExpectCity { get; set; }

        /// <summary>
        /// <para>The expiration time of the binding relationship. Unit: seconds.</para>
        /// <remarks>
        /// <para>The time must be at least 60 seconds later than the current time.</para>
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
        /// <para>The extension field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Extend")]
        [Validation(Required=false)]
        public string Extend { get; set; }

        /// <summary>
        /// <para>Specifies whether to record all calls generated for this binding relationship. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Records calls.</description></item>
        /// <item><description><b>false</b>: Does not record calls. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsRecordingEnabled")]
        [Validation(Required=false)]
        public bool? IsRecordingEnabled { get; set; }

        /// <summary>
        /// <para>The number type.</para>
        /// <remarks>
        /// <para>This parameter was used for the legacy Alibaba Dayu customer number type. The Dayu platform has been fully migrated to the cloud. You can ignore this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>AXB_170</para>
        /// </summary>
        [NameInMap("NoType")]
        [Validation(Required=false)]
        public string NoType { get; set; }

        /// <summary>
        /// <para>The external business extension field. This parameter is returned in the call record receipt message.</para>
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
        /// <para>Number A of the AXN private number.
        /// Number A can be a mobile phone number or a landline number. If you use a landline number, you must add the area code. Do not add a hyphen between the area code and the phone number.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>139****0000</para>
        /// </summary>
        [NameInMap("PhoneNoA")]
        [Validation(Required=false)]
        public string PhoneNoA { get; set; }

        /// <summary>
        /// <para>Number B of the AXN private number. Number B can be a mobile phone number or a landline number. If you use a landline number, you must add the area code. Do not add a hyphen between the area code and the phone number.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>When Number A dials Number X, the call is forwarded to Number B by default. If Number B is not set, the call cannot be connected.</description></item>
        /// <item><description>When Number A dials Number X, the call is forwarded to Number B only when the <b>Number A callback mode</b> is set to <b>Default mode</b>. If it is not set to <b>Default mode</b>, the call cannot be connected.</description></item>
        /// <item><description>To modify the <b>Number A callback mode</b>, go to <a href="https://dyplsnext.console.aliyun.com/number-pool?resType=1">Number Pool Management</a> &gt; filter by <b>AXN private number</b> &gt; <b>Number Pool Management</b> &gt; <b>Number A callback mode</b> &gt; <b>Adjust Configuration</b>.</description></item>
        /// <item><description>To update Number B, call the <a href="https://www.alibabacloud.com/help/en/pnp/developer-reference/api-dyplsapi-2017-05-25-updatesubscription">UpdateSubscription</a> operation.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>138****0000</para>
        /// </summary>
        [NameInMap("PhoneNoB")]
        [Validation(Required=false)]
        public string PhoneNoB { get; set; }

        /// <summary>
        /// <para>Number X of the AXN private number. Number X is a private number that you have <a href="https://dyplsnext.console.aliyun.com/numberbuy?spm=a2c4g.11186623.0.0.7e6449bbtiHP8m">purchased</a> in the console.</para>
        /// <remarks>
        /// <para>If Number X is not specified, a number is randomly selected from the specified number pool based on the ExpectCity parameter and used as Number X.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>139****1111</para>
        /// </summary>
        [NameInMap("PhoneNoX")]
        [Validation(Required=false)]
        public string PhoneNoX { get; set; }

        /// <summary>
        /// <para>The key of the number pool. You can obtain the key on the <a href="https://dyplsnext.console.aliyun.com/number-pool?spm=a2c4g.11186623.0.0.7e6449bbtiHP8m">Number Pool Management</a> page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FC2256****</para>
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
        /// <para>Settings for the corporate ringtone for dial-up to Number X after the AXN privacy number is attached.</para>
        /// <para>Specify the <b>ringtone field</b> and the <b>ringtone encoding</b> for this parameter.</para>
        /// <para>Valid values for the <b>ringtone field</b>:</para>
        /// <list type="bullet">
        /// <item><description>AXNRing_AB: the ringtone Settings played before the dial-up from Number A to Number X is connected (with a callback number).</description></item>
        /// <item><description>AXNRing_A: the ringtone Settings played before the dial-up from Number A to Number X is connected (without a callback number).</description></item>
        /// <item><description>AXNRing_N: the ringtone Settings played before the dial-up from Number N to Number X is connected.</description></item>
        /// <item><description>AXNRing_A_PICKUP: the ringtone Settings played after the dial-up from Number A to Number X is connected.</description></item>
        /// <item><description>AXNRing_N_PICKUP: the ringtone Settings played after the dial-up from Number N to Number X is connected.</description></item>
        /// <item><description>CALLED_PLAY_CODE: the audio played after the callee answers the dial-up (regardless of whether Number A or Number N initiates the dial-up).</description></item>
        /// </list>
        /// <para><b>Ringtone encoding</b>:</para>
        /// <para>You can obtain the corporate ringtone encoding on the <a href="https://dyplsnext.console.aliyun.com/number-pool/ringtone?resType=1">Corporate Ringtone Management</a> page in the privacy protection console.</para>
        /// <para><b>Example</b>:</para>
        /// <para>To configure the ringtone Settings played before the dial-up from Number A to Number X is connected (without a callback number), enter &quot;AXNRing_A&quot;: &quot;1000****1&quot;.</para>
        /// <remarks>
        /// <para>The corporate ringtone prioritizes the ringtone Settings at the attach level. If no ringtone Settings are set at the attach level or the Settings do not take effect, the ringtone at the number pool level is used.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;AXNRing_N&quot;: &quot;1000<b><b>1&quot;,
        ///   &quot;AXNRing_A&quot;: &quot;1000</b></b>1&quot;
        /// }</para>
        /// </summary>
        [NameInMap("RingConfig")]
        [Validation(Required=false)]
        public string RingConfig { get; set; }

    }

}
