// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class ImportImageRequest : TeaModel {
        /// <summary>
        /// <para>The system architecture. Valid values:<br></para>
        /// <list type="bullet">
        /// <item><description>x86_64</description></item>
        /// </list>
        /// <para>Only x86_64 is supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>x86_64</para>
        /// </summary>
        [NameInMap("Architecture")]
        [Validation(Required=false)]
        public string Architecture { get; set; }

        /// <summary>
        /// <para><c>Image type</c>
        /// ens_vm: ENS virtual machine image (default).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ens_vm</para>
        /// </summary>
        [NameInMap("ComputeType")]
        [Validation(Required=false)]
        public string ComputeType { get; set; }

        /// <summary>
        /// <para>The list of custom image information.</para>
        /// </summary>
        [NameInMap("DiskDeviceMapping")]
        [Validation(Required=false)]
        public List<ImportImageRequestDiskDeviceMapping> DiskDeviceMapping { get; set; }
        public class ImportImageRequestDiskDeviceMapping : TeaModel {
            /// <summary>
            /// <para>The OSS bucket where the image is stored.</para>
            /// 
            /// <b>Example:</b>
            /// <para>www-cn</para>
            /// </summary>
            [NameInMap("OSSBucket")]
            [Validation(Required=false)]
            public string OSSBucket { get; set; }

            /// <summary>
            /// <para>The name (key) of the image file saved in the OSS bucket after the image is uploaded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image-bucket</para>
            /// </summary>
            [NameInMap("OSSObject")]
            [Validation(Required=false)]
            public string OSSObject { get; set; }

            /// <summary>
            /// <para>The region where the image is located.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("OSSRegion")]
            [Validation(Required=false)]
            public string OSSRegion { get; set; }

        }

        /// <summary>
        /// <para>The supported image formats. <notice>(QCOW2 is not supported)</notice> Valid values:</para>
        /// <list type="bullet">
        /// <item><description>raw</description></item>
        /// <item><description>vdi</description></item>
        /// <item><description>vmdk</description></item>
        /// <item><description>vhd</description></item>
        /// <item><description>tar.gz</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qcow2</para>
        /// </summary>
        [NameInMap("ImageFormat")]
        [Validation(Required=false)]
        public string ImageFormat { get; set; }

        /// <summary>
        /// <para>The image name. The name must be 2 to 128 characters in length and can contain letters, digits, half-width colons (:), underscores (_), and hyphens (-). It must start with a letter or a Chinese character and cannot start with http:// or https://.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Image name</para>
        /// </summary>
        [NameInMap("ImageName")]
        [Validation(Required=false)]
        public string ImageName { get; set; }

        /// <summary>
        /// <para>The image license type. Valid values: Aliyun (Alibaba Cloud license) and BYOL (Bring Your Own License).</para>
        /// 
        /// <b>Example:</b>
        /// <para>Aliyun</para>
        /// </summary>
        [NameInMap("LicenseType")]
        [Validation(Required=false)]
        public string LicenseType { get; set; }

        /// <summary>
        /// <para>The OSS bucket where the image file is stored.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tmp-hybrid</para>
        /// </summary>
        [NameInMap("OSSBucket")]
        [Validation(Required=false)]
        public string OSSBucket { get; set; }

        /// <summary>
        /// <para>The name of the image file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>image-test</para>
        /// </summary>
        [NameInMap("OSSObject")]
        [Validation(Required=false)]
        public string OSSObject { get; set; }

        /// <summary>
        /// <para>The region where the image is located. Only cn-beijing is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("OSSRegion")]
        [Validation(Required=false)]
        public string OSSRegion { get; set; }

        /// <summary>
        /// <para>The operating system platform type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>windows</description></item>
        /// <item><description>linux</description></item>
        /// </list>
        /// <para>Only linux is supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>linux</para>
        /// </summary>
        [NameInMap("OSType")]
        [Validation(Required=false)]
        public string OSType { get; set; }

        /// <summary>
        /// <para>The version of the operating system distribution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6.8</para>
        /// </summary>
        [NameInMap("OSVersion")]
        [Validation(Required=false)]
        public string OSVersion { get; set; }

        /// <summary>
        /// <para>The operating system distribution. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>centos</description></item>
        /// <item><description>ubuntu</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>centos</para>
        /// </summary>
        [NameInMap("Platform")]
        [Validation(Required=false)]
        public string Platform { get; set; }

        /// <summary>
        /// <para>The destination OSS region where the image is to be stored.<br></para>
        /// <remarks>
        /// <para>Only cn-beijing and ap-southeast-1 are supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("TargetOSSRegionId")]
        [Validation(Required=false)]
        public string TargetOSSRegionId { get; set; }

    }

}
