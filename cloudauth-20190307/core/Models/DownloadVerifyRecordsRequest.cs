// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class DownloadVerifyRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The query conditions in JSON string format. This parameter includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>DownloadMode</b> (String): The download mode.<list type="bullet">
        /// <item><description>Example value: sync</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>InvokeType</b> (String): The product solution, which corresponds to <b>ProductType</b>.</description></item>
        /// <item><description><b>SceneIdList</b> (List<Long>): The list of scene IDs.</description></item>
        /// <item><description><b>StatisticsType</b> (String): The statistics type.<list type="bullet">
        /// <item><description>day</description></item>
        /// <item><description>month</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>StartDate</b> (String): The start time of the query.<list type="bullet">
        /// <item><description>Example value: 2025-09-17 00:00:00 +0800</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>EndDate</b> (String): The end time of the query.<list type="bullet">
        /// <item><description>Example value: 2025-10-16 23:59:59 +0800</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>ProductProgramList</b>: The list of product codes corresponding to the product solution to be queried.<list type="bullet">
        /// <item><description>Example value: [&quot;FINANCE_FACE_VERIFY&quot;,&quot;MFVC&quot;]</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>Code</b> (Information verification API):<list type="bullet">
        /// <item><description><b>ID_CARD_2_META</b>: Two-element verification for ID cards</description></item>
        /// <item><description><b>ID_PERIOD</b>: ID card validity period verification</description></item>
        /// <item><description><b>MOBILE_ONLINE_LENGTH</b>: Mobile phone in-network duration</description></item>
        /// <item><description><b>MOBILE_ONLINE_STATUS</b>: Mobile phone in-network status</description></item>
        /// <item><description><b>MOBILE_3_META_SIMPLE</b>: Simplified three-element verification for mobile phone numbers</description></item>
        /// <item><description><b>MOBILE_3_META</b>: Detailed three-element verification for mobile phone numbers</description></item>
        /// <item><description><b>MOBILE_2_META</b>: Two-element verification for mobile phone numbers</description></item>
        /// <item><description><b>BANK_CARD_N_META</b>: Detailed bank card verification</description></item>
        /// <item><description><b>MOBILE_DETECT</b>: Phone number detection </description></item>
        /// <item><description><b>VEHICLE_N_META</b>: Enhanced vehicle element verification</description></item>
        /// <item><description><b>VEHICLE_PENTA_INFO</b>: Five-item vehicle information recognition</description></item>
        /// <item><description><b>VEHICLE_LICENSE_INFO</b>: Vehicle information recognition</description></item>
        /// <item><description><b>VEHICLE_INSURE_DATE</b>: Vehicle insurance date query</description></item>
        /// <item><description><b>VEHICLE_CHECK</b>: Vehicle element verification</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>ProductCode</b> (Information verification): Same as Code.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ProductType&quot;:&quot;INVOKE_STATISTICS&quot;,&quot;BizParam&quot;:{&quot;DownloadMode&quot;:&quot;sync&quot;,&quot;InvokeType&quot;:&quot;FINANCE_VERIFY&quot;,&quot;SceneIdList&quot;:&quot;[]&quot;,&quot;ProductProgramList&quot;:&quot;[&quot;FINANCE_FACE_VERIFY&quot;,&quot;MFVC&quot;,&quot;PV_FV&quot;,&quot;CLOUD_FACE_CAPTURE&quot;,&quot;FACE_GUARD&quot;,&quot;PV_FC&quot;]&quot;,&quot;StatisticsType&quot;:&quot;day&quot;,&quot;StartDate&quot;:&quot;2025-09-17 00:00:00 +0800&quot;,&quot;EndDate&quot;:&quot;2025-10-16 23:59:59 +0800&quot;}}</para>
        /// </summary>
        [NameInMap("BizParam")]
        [Validation(Required=false)]
        public string BizParam { get; set; }

        /// <summary>
        /// <para>The product type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>FINANCE_VERIFY</b>: Financial-grade ID Verification</description></item>
        /// <item><description><b>SMART_VERIFY</b>: Enhanced ID Verification (discontinued)</description></item>
        /// <item><description><b>FACE_VERIFY</b>: ID Verification (discontinued)</description></item>
        /// <item><description><b>INFO_CHECK_STATISTICS</b>: Information verification</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FINANCE_VERIFY</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

    }

}
