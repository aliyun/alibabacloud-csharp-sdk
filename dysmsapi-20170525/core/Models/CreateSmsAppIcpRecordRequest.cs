// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class CreateSmsAppIcpRecordRequest : TeaModel {
        /// <summary>
        /// <para>The ICP filing approval date. The format is YYYY-MM-DD.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-05-22</para>
        /// </summary>
        [NameInMap("AppApprovalDate")]
        [Validation(Required=false)]
        public string AppApprovalDate { get; set; }

        /// <summary>
        /// <para>The ICP filing/license number. The length cannot exceed 15 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>浙B2-20080101</para>
        /// </summary>
        [NameInMap("AppIcpLicenseNumber")]
        [Validation(Required=false)]
        public string AppIcpLicenseNumber { get; set; }

        /// <summary>
        /// <para>The fileKey of the APP-ICP filing details screenshot.</para>
        /// <ol>
        /// <item><description><para>ICP filing query method:
        /// Go to the <a href="https://beian.miit.gov.cn/#/Integrated/recordQuery">MIIT Service Platform</a> to query the ICP filing and go to the details page.</para>
        /// </description></item>
        /// <item><description><para>ICP filing file information uploaded to OSS. File upload requirements:</para>
        /// </description></item>
        /// </ol>
        /// <list type="bullet">
        /// <item><description>The name of the file to be uploaded cannot contain Chinese characters or special characters.</description></item>
        /// <item><description>Only JPG, PNG, GIF, and JPEG image formats are supported. The image size cannot exceed 5 MB.</description></item>
        /// <item><description>The screenshot must contain the complete URL.</description></item>
        /// <item><description>Select APP for the filing type in the search.</description></item>
        /// <item><description>The name of the sponsoring unit must be exactly the same as the name of the enterprise or institution associated with the signature qualification.</description></item>
        /// <item><description>The ICP filing/license number must be complete and clear.</description></item>
        /// <item><description>The service name must be exactly the same as the signature name.</description></item>
        /// </list>
        /// <ol start="3">
        /// <item><description>How to obtain the fileKey: <a href="https://help.aliyun.com/document_detail/2833114.html">Upload files through OSS</a>.</description></item>
        /// </ol>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456/test1719383196031.jpg</para>
        /// </summary>
        [NameInMap("AppIcpRecordPic")]
        [Validation(Required=false)]
        public string AppIcpRecordPic { get; set; }

        /// <summary>
        /// <para>ICP filing: the name of the sponsoring unit. The length cannot exceed 50 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud Computing Ltd</para>
        /// </summary>
        [NameInMap("AppPrincipalUnitName")]
        [Validation(Required=false)]
        public string AppPrincipalUnitName { get; set; }

        /// <summary>
        /// <para>The OSS key of the APP actual runtime screenshot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample value sample value sample value</para>
        /// </summary>
        [NameInMap("AppRuntimePic")]
        [Validation(Required=false)]
        public string AppRuntimePic { get; set; }

        /// <summary>
        /// <para>ICP filing: the service name. The length cannot exceed 15 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("AppServiceName")]
        [Validation(Required=false)]
        public string AppServiceName { get; set; }

        /// <summary>
        /// <para>The OSS key of the APP app store download screenshot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample value sample value sample value</para>
        /// </summary>
        [NameInMap("AppStoreDownloadPic")]
        [Validation(Required=false)]
        public string AppStoreDownloadPic { get; set; }

        /// <summary>
        /// <para>The APP app store link.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The link must start with http:// or https://.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://apps.apple.com/cn/app/alibaba-cloud/id981011420">https://apps.apple.com/cn/app/alibaba-cloud/id981011420</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
