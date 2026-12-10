// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListImageResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The total count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The returned data object.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListImageResponseBodyData> Data { get; set; }
        public class ListImageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The tenant ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The application configurations.</para>
            /// </summary>
            [NameInMap("AppList")]
            [Validation(Required=false)]
            public List<ListImageResponseBodyDataAppList> AppList { get; set; }
            public class ListImageResponseBodyDataAppList : TeaModel {
                /// <summary>
                /// <para>The application ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ca-xxx</para>
                /// </summary>
                [NameInMap("AppId")]
                [Validation(Required=false)]
                public string AppId { get; set; }

                /// <summary>
                /// <para>The application name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Application name</para>
                /// </summary>
                [NameInMap("AppName")]
                [Validation(Required=false)]
                public string AppName { get; set; }

            }

            /// <summary>
            /// <para>The base image ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>imgc-xxx</para>
            /// </summary>
            [NameInMap("BaseImageId")]
            [Validation(Required=false)]
            public string BaseImageId { get; set; }

            /// <summary>
            /// <para>The base image version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iv-xxx</para>
            /// </summary>
            [NameInMap("BaseImageVersion")]
            [Validation(Required=false)]
            public string BaseImageVersion { get; set; }

            /// <summary>
            /// <para>The business type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BizType")]
            [Validation(Required=false)]
            public int? BizType { get; set; }

            /// <summary>
            /// <para>Indicates whether compatibility mode is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CompatibleMode")]
            [Validation(Required=false)]
            public bool? CompatibleMode { get; set; }

            /// <summary>
            /// <para>The size of the data cloud disk. Unit: GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("DataDiskSize")]
            [Validation(Required=false)]
            public int? DataDiskSize { get; set; }

            /// <summary>
            /// <para>The image description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Description</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The distribution name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ubuntu 22.04 64-bit</para>
            /// </summary>
            [NameInMap("Distro")]
            [Validation(Required=false)]
            public string Distro { get; set; }

            /// <summary>
            /// <para>The driver information list.</para>
            /// </summary>
            [NameInMap("DriverList")]
            [Validation(Required=false)]
            public List<string> DriverList { get; set; }

            /// <summary>
            /// <para>The ID of the environment where the image is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env-164c321f405ca84143e4b730dbe4</para>
            /// </summary>
            [NameInMap("EnvironmentId")]
            [Validation(Required=false)]
            public string EnvironmentId { get; set; }

            /// <summary>
            /// <para>The list of image feature tags.</para>
            /// </summary>
            [NameInMap("FeatureList")]
            [Validation(Required=false)]
            public List<string> FeatureList { get; set; }

            /// <summary>
            /// <remarks>
            /// <para>This parameter is not available for public use.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>The FOTA channel supported by the image. Not enabled</para>
            /// </summary>
            [NameInMap("FotaChannel")]
            [Validation(Required=false)]
            public string FotaChannel { get; set; }

            /// <summary>
            /// <para>The FOTA version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2.3.0-xxx</para>
            /// </summary>
            [NameInMap("FotaVersion")]
            [Validation(Required=false)]
            public string FotaVersion { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-04-25 15:13:57</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-04-25 15:13:57</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public string GmtModified { get; set; }

            /// <summary>
            /// <para>The image creation mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>BUILDER_MANUAL</para>
            /// </summary>
            [NameInMap("ImageCreateMode")]
            [Validation(Required=false)]
            public string ImageCreateMode { get; set; }

            /// <summary>
            /// <para>The URL of the image icon.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://img.alicdn.com/imgextra/i1/O1CN01no88qo****-4096-4096.png">https://img.alicdn.com/imgextra/i1/O1CN01no88qo****-4096-4096.png</a></para>
            /// </summary>
            [NameInMap("ImageIconUrl")]
            [Validation(Required=false)]
            public string ImageIconUrl { get; set; }

            /// <summary>
            /// <para>The image ID. System image IDs have specific meanings, while custom image IDs are automatically generated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>imgc-xxxx</para>
            /// </summary>
            [NameInMap("ImageId")]
            [Validation(Required=false)]
            public string ImageId { get; set; }

            /// <summary>
            /// <para>The image name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DemoImage</para>
            /// </summary>
            [NameInMap("ImageName")]
            [Validation(Required=false)]
            public string ImageName { get; set; }

            /// <summary>
            /// <para>The layered valid region information.</para>
            /// </summary>
            [NameInMap("ImageRegionDistributeList")]
            [Validation(Required=false)]
            public List<ListImageResponseBodyDataImageRegionDistributeList> ImageRegionDistributeList { get; set; }
            public class ListImageResponseBodyDataImageRegionDistributeList : TeaModel {
                /// <summary>
                /// <para>The image ID. System image IDs have specific meanings, while custom image IDs are automatically generated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>imgc-xxx</para>
                /// </summary>
                [NameInMap("ImageId")]
                [Validation(Required=false)]
                public string ImageId { get; set; }

                /// <summary>
                /// <para>The progress percentage.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70%</para>
                /// </summary>
                [NameInMap("Progress")]
                [Validation(Required=false)]
                public string Progress { get; set; }

                /// <summary>
                /// <para>The supported region.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>INIT</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The image version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iv-xxx</para>
                /// </summary>
                [NameInMap("VersionId")]
                [Validation(Required=false)]
                public string VersionId { get; set; }

            }

            /// <summary>
            /// <para>The region.</para>
            /// </summary>
            [NameInMap("ImageRegionList")]
            [Validation(Required=false)]
            public List<string> ImageRegionList { get; set; }

            /// <summary>
            /// <para>The image type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>User</para>
            /// </summary>
            [NameInMap("ImageType")]
            [Validation(Required=false)]
            public string ImageType { get; set; }

            /// <summary>
            /// <para>The image language. If the package type is VHD or Container, this property is inherited from the image whose package type is ECS in the same image combination.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zh-CN</para>
            /// </summary>
            [NameInMap("Language")]
            [Validation(Required=false)]
            public string Language { get; set; }

            /// <summary>
            /// <para>The latest sub-version of the image. An image consists of multiple sub-versions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iv-xxx</para>
            /// </summary>
            [NameInMap("LatestVersionId")]
            [Validation(Required=false)]
            public string LatestVersionId { get; set; }

            /// <summary>
            /// <para>Specifies whether the current version is the active version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("OnlineVersion")]
            [Validation(Required=false)]
            public bool? OnlineVersion { get; set; }

            /// <summary>
            /// <para>The online version ID of the current image. The main image information is read from this sub-version. An image consists of multiple sub-versions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iv-xxxx</para>
            /// </summary>
            [NameInMap("OnlineVersionId")]
            [Validation(Required=false)]
            public string OnlineVersionId { get; set; }

            /// <summary>
            /// <para>The image type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Windows</para>
            /// </summary>
            [NameInMap("OsType")]
            [Validation(Required=false)]
            public string OsType { get; set; }

            /// <summary>
            /// <para>The image package type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS</para>
            /// </summary>
            [NameInMap("PackageType")]
            [Validation(Required=false)]
            public string PackageType { get; set; }

            /// <summary>
            /// <para>The parent image ID. This ID only indicates the inheritance relationship. System images do not have parent images.</para>
            /// 
            /// <b>Example:</b>
            /// <para>imgc-xxx</para>
            /// </summary>
            [NameInMap("ParentImageId")]
            [Validation(Required=false)]
            public string ParentImageId { get; set; }

            /// <summary>
            /// <para>The parent image version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iv-xxx</para>
            /// </summary>
            [NameInMap("ParentImageVersion")]
            [Validation(Required=false)]
            public string ParentImageVersion { get; set; }

            /// <summary>
            /// <para>The operating system platform of the image.</para>
            /// <remarks>
            /// <para>If the package type is VHD or Container, this property is inherited from the image whose package type is ECS in the same image combination.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>33</para>
            /// </summary>
            [NameInMap("Platform")]
            [Validation(Required=false)]
            public int? Platform { get; set; }

            /// <summary>
            /// <para>The system platform name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Windows Server 2022</para>
            /// </summary>
            [NameInMap("PlatformName")]
            [Validation(Required=false)]
            public string PlatformName { get; set; }

            /// <summary>
            /// <para>The product type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CloudApp</para>
            /// </summary>
            [NameInMap("ProductType")]
            [Validation(Required=false)]
            public string ProductType { get; set; }

            /// <summary>
            /// <para>The protocol type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ASP</para>
            /// </summary>
            [NameInMap("ProtocolType")]
            [Validation(Required=false)]
            public string ProtocolType { get; set; }

            /// <summary>
            /// <para>The image rating out of 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>95</para>
            /// </summary>
            [NameInMap("Rating")]
            [Validation(Required=false)]
            public int? Rating { get; set; }

            /// <summary>
            /// <para>The supported resource type of the image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;eds.cpu.category&quot;]</para>
            /// </summary>
            [NameInMap("ResourceInstanceCategory")]
            [Validation(Required=false)]
            public string ResourceInstanceCategory { get; set; }

            /// <summary>
            /// <para>The scenario description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AIGC</para>
            /// </summary>
            [NameInMap("Scene")]
            [Validation(Required=false)]
            public string Scene { get; set; }

            /// <summary>
            /// <para>The session type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SINGLE_SESSION</para>
            /// </summary>
            [NameInMap("SessionType")]
            [Validation(Required=false)]
            public string SessionType { get; set; }

            /// <summary>
            /// <para>The list of cloud disk snapshots associated with the image, including the version, purpose, binding type, disk medium, and capacity of each snapshot. This field may be omitted or return an empty list if the image has no associated snapshots or if the snapshots have no available region distribution information.</para>
            /// </summary>
            [NameInMap("SnapshotList")]
            [Validation(Required=false)]
            public List<ListImageResponseBodyDataSnapshotList> SnapshotList { get; set; }
            public class ListImageResponseBodyDataSnapshotList : TeaModel {
                /// <summary>
                /// <para>The object type to which the disk associated with the snapshot is attached.</para>
                /// <list type="bullet">
                /// <item><description><c>user</c>: Attached to a user.</description></item>
                /// <item><description><c>node</c>: Attached to a resource node.</description></item>
                /// <item><description><c>appInstancePersistent</c>: Attached to a persistent session.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>node</para>
                /// </summary>
                [NameInMap("BindType")]
                [Validation(Required=false)]
                public string BindType { get; set; }

                /// <summary>
                /// <para>The cloud disk type of the disk corresponding to the snapshot. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>cloud</c>: Standard cloud disk.</description></item>
                /// <item><description><c>cloud_efficiency</c>: Ultra disk.</description></item>
                /// <item><description><c>cloud_ssd</c>: Standard SSD.</description></item>
                /// <item><description><c>cloud_essd</c>: ESSD.</description></item>
                /// <item><description><c>cloud_auto</c>: ESSD AutoPL.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>cloud_essd</para>
                /// </summary>
                [NameInMap("DiskCategory")]
                [Validation(Required=false)]
                public string DiskCategory { get; set; }

                /// <summary>
                /// <para>The specific purpose classification of the cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>COMPONENT_WY</c>: WUYING component disk.</description></item>
                /// <item><description><c>COMPONENT_BIZ</c>: business component disk.</description></item>
                /// <item><description><c>COMPONENT_GPU</c>: GPU component disk.</description></item>
                /// <item><description><c>USER_SYSTEM</c>: user system cloud disk.</description></item>
                /// <item><description><c>USER_DATA</c>: user data cloud disk.</description></item>
                /// <item><description><c>CONTAINER_IMAGE</c>: container image disk.</description></item>
                /// <item><description><c>CACHE_OSS</c>: Object Storage Service (OSS) cache disk.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>CONTAINER_IMAGE</para>
                /// </summary>
                [NameInMap("DiskSubType")]
                [Validation(Required=false)]
                public string DiskSubType { get; set; }

                /// <summary>
                /// <para>The purpose of the cloud disk corresponding to the snapshot. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>SYSTEM</c>: system cloud disk.</description></item>
                /// <item><description><c>DATA</c>: data cloud disk that retains data.</description></item>
                /// <item><description><c>IMMUTABLE_DATA</c>: read-only data cloud disk that does not retain data.</description></item>
                /// <item><description><c>COMPONENT</c>: component disk used to provide runtime components.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DATA</para>
                /// </summary>
                [NameInMap("DiskType")]
                [Validation(Required=false)]
                public string DiskType { get; set; }

                /// <summary>
                /// <para>The size of the disk corresponding to the snapshot, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public int? Size { get; set; }

                /// <summary>
                /// <para>The snapshot ID, which is used together with VersionId to identify the snapshot and its version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>snap-WuyingW****</para>
                /// </summary>
                [NameInMap("SnapshotId")]
                [Validation(Required=false)]
                public string SnapshotId { get; set; }

                /// <summary>
                /// <para>The snapshot version identifier, which is used together with SnapshotId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sv-0aae4rg****</para>
                /// </summary>
                [NameInMap("VersionId")]
                [Validation(Required=false)]
                public string VersionId { get; set; }

            }

            /// <summary>
            /// <para>The image status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INIT</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The supported language list.</para>
            /// </summary>
            [NameInMap("SupportedLanguageList")]
            [Validation(Required=false)]
            public List<string> SupportedLanguageList { get; set; }

            /// <summary>
            /// <para>The size of the system cloud disk. Unit: GiB.</para>
            /// <remarks>
            /// <para>The system cloud disk size cannot be smaller than the image file.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>40</para>
            /// </summary>
            [NameInMap("SystemDiskSize")]
            [Validation(Required=false)]
            public int? SystemDiskSize { get; set; }

            /// <summary>
            /// <para>The tag list.</para>
            /// </summary>
            [NameInMap("TagList")]
            [Validation(Required=false)]
            public List<ListImageResponseBodyDataTagList> TagList { get; set; }
            public class ListImageResponseBodyDataTagList : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1630348213973321</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>inner</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The image version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>iv-xxx</para>
            /// </summary>
            [NameInMap("VersionId")]
            [Validation(Required=false)]
            public string VersionId { get; set; }

            /// <summary>
            /// <para>The version name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v0.1.0</para>
            /// </summary>
            [NameInMap("VersionName")]
            [Validation(Required=false)]
            public string VersionName { get; set; }

            /// <summary>
            /// <para>Indicates whether cloud disk encryption is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("VolumeEncryptionEnabled")]
            [Validation(Required=false)]
            public bool? VolumeEncryptionEnabled { get; set; }

            /// <summary>
            /// <para>The ID of the Key Management Service (KMS) key used when cloud disk encryption is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a7b3c0c8-xxxx</para>
            /// </summary>
            [NameInMap("VolumeEncryptionKey")]
            [Validation(Required=false)]
            public string VolumeEncryptionKey { get; set; }

        }

        /// <summary>
        /// <para>The message returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number of the returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of items returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8737D130-BFD0-5D51-96F6-C08EB1139A25</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
