// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryDigitalSignByNameResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial. This field is returned only when RAM authentication fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The request status code. A value of OK indicates success, and other values indicate error codes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description>gmtModified: The last modification time.</description></item>
        /// <item><description>creator: The ID of the creator.</description></item>
        /// <item><description>signName: The name of the SMS signature.</description></item>
        /// <item><description>qualificationId: The qualification ID, which is the ID of the qualification created by using the API operation or the console.</description></item>
        /// <item><description>signIndustry: The industry type. Valid values: 0: General (GENERAL). 1: E-commerce and retail (ECOMMERCE).</description></item>
        /// <item><description>signVersion: The signature version. The number is updated upon version iteration. The current value is 1.</description></item>
        /// <item><description>telecomRegisterStatus: The registration status with China Telecom. Valid values: 0: Registration failed. 3: Registration succeeded. -1: Registering. -2: Not registered.</description></item>
        /// <item><description>signCode: The code of the SMS signature.</description></item>
        /// <item><description>gmtCreate: The creation time.</description></item>
        /// <item><description>signId: The signature ID, which is the unique identifier of the signature in the system.</description></item>
        /// <item><description>mobileRegisterStatus: The registration status with China Mobile.</description></item>
        /// <item><description>SignSource: The source of the signature. Valid values: 0: The full name or abbreviation of an enterprise or institution. 2: The full name or abbreviation of an app. 5: The full name or abbreviation of a trademark. 7: E-commerce or flagship store (this type can only be created by using the API operation).</description></item>
        /// <item><description>mobileAvailableStatus: The availability on China Mobile. Valid values: 0: Unavailable. 1: Available. When creating a template or sending a digital SMS message, select an available signature whenever possible.</description></item>
        /// <item><description>unicomRegisterStatus: The registration status with China Unicom. Valid values: 0: Registration failed. 3: Registration succeeded. -1: Registering. -2: Not registered.</description></item>
        /// <item><description>unicomAvailableStatus: The availability on China Unicom. Valid values: 0: Unavailable. 1: Available. When creating a template or sending a digital SMS message, select an available signature whenever possible.</description></item>
        /// <item><description>telecomAvailableStatus: The availability on China Telecom. Valid values: 0: Unavailable. 1: Available. When creating a template or sending a digital SMS message, select an available signature whenever possible.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;gmtModified&quot;:1770005896000,&quot;creator&quot;:&quot;UID:1498275912899720&quot;,&quot;signName&quot;:&quot;Rejection reason&quot;,&quot;qualificationId&quot;:2757722,&quot;qualificationVersion&quot;:1768974751432,&quot;signIndustry&quot;:0,&quot;registerStatueReason&quot;:{},&quot;signVersion&quot;:1,&quot;remark&quot;:&quot;&quot;,&quot;telecomRegisterStatus&quot;:-1,&quot;signCode&quot;:&quot;DIGSIGN_100000168688001_1769050485148_pYZu1&quot;,&quot;gmtCreate&quot;:1769050485000,&quot;signId&quot;:22784769,&quot;mobileRegisterStatus&quot;:-1,&quot;signSource&quot;:0,&quot;mobileAvailableStatus&quot;:0,&quot;attachmentList&quot;:[],&quot;unicomRegisterStatus&quot;:3,&quot;unicomAvailableStatus&quot;:1,&quot;signType&quot;:1,&quot;telecomAvailableStatus&quot;:0,&quot;extendMessage&quot;:&quot;{}&quot;}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public Dictionary<string, object> Data { get; set; }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F655A8D5-B967-440B-8683-DAD6FF8DE990</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values: true: Successful. false: Failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
