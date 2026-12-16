// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateImageRequest : TeaModel {
        /// <summary>
        /// <para>The visibility of the image. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Public: The image is visible to all users.</description></item>
        /// <item><description>Private: The image is visible only to the creator.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Public</para>
        /// </summary>
        [NameInMap("Accessibility")]
        [Validation(Required=false)]
        public string Accessibility { get; set; }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC) associated with the ACR instance. This parameter is required if you reference an ACR image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-xxx</para>
        /// </summary>
        [NameInMap("AcrAssociatedVpcId")]
        [Validation(Required=false)]
        public string AcrAssociatedVpcId { get; set; }

        /// <summary>
        /// <para>The ACR instance ID. This parameter is required if you reference an ACR image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acr_instance_id</para>
        /// </summary>
        [NameInMap("AcrInstanceId")]
        [Validation(Required=false)]
        public string AcrInstanceId { get; set; }

        /// <summary>
        /// <para>The build configuration of the image. This parameter is required when ProviderType is set to DataWorks. If this parameter is missing, the operation returns error code 100701.</para>
        /// </summary>
        [NameInMap("BuildConfig")]
        [Validation(Required=false)]
        public CreateImageRequestBuildConfig BuildConfig { get; set; }
        public class CreateImageRequestBuildConfig : TeaModel {
            /// <summary>
            /// <para>The build type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PackageInstallation</para>
            /// </summary>
            [NameInMap("BuildType")]
            [Validation(Required=false)]
            public string BuildType { get; set; }

            /// <summary>
            /// <para>The list of pre-installation scripts. This parameter is required and must be a non-empty array when BuildType is set to PackageInstallation.</para>
            /// </summary>
            [NameInMap("PackageInstallationScripts")]
            [Validation(Required=false)]
            public List<CreateImageRequestBuildConfigPackageInstallationScripts> PackageInstallationScripts { get; set; }
            public class CreateImageRequestBuildConfigPackageInstallationScripts : TeaModel {
                /// <summary>
                /// <para>The content of the script. When you specify package names, separate multiple package names with commas (,). To find the supported package names for a specific type, log on to the DataWorks console in the target region, go to the Image Management page, and view the package drop-down list when you create a custom image. For more information, see <a href="https://www.alibabacloud.com/help/en/dataworks/user-guide/custom-image/">Custom image</a>. If an unsupported package name is specified, error code 100701 (Not supported package name) is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>requests</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The script type. Specify the value with the exact capitalization as the enumerated value. When you construct a request based on the response of an image query operation, use the corresponding enumerated value. For example, write PYTHON3 as Python3.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Python3</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The client token for idempotence.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dasfsd-94fqwe-da8d</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the image. The description can be up to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>create by xxxx</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to synchronize the image to MaxCompute. Specify this parameter when you reference an ACR image. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableSyncMaxCompute")]
        [Validation(Required=false)]
        public bool? EnableSyncMaxCompute { get; set; }

        /// <summary>
        /// <para>The URI of the image. This parameter is required if you reference an ACR image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>registry-vpc.cn-beijing.cr.aliyuncs.com/namespace/image:0.1.0</para>
        /// </summary>
        [NameInMap("ImageUri")]
        [Validation(Required=false)]
        public string ImageUri { get; set; }

        /// <summary>
        /// <para>The name of the image. The name can contain lowercase letters, digits, and underscores (_), and can be up to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>task_image_001</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The namespace of the image. If you reference a DataWorks official image, set this parameter to DataWorks Default.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>namespace_name</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The image ID provided by the image provider. This parameter is required if you reference a DataWorks official image.</para>
        /// 
        /// <b>Example:</b>
        /// <para>System_shell_20251201</para>
        /// </summary>
        [NameInMap("ProviderImageId")]
        [Validation(Required=false)]
        public string ProviderImageId { get; set; }

        /// <summary>
        /// <para>The reference type of the image. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ACR: ACR image repository.</description></item>
        /// <item><description>DataWorks: DataWorks official image.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACR</para>
        /// </summary>
        [NameInMap("ProviderType")]
        [Validation(Required=false)]
        public string ProviderType { get; set; }

        /// <summary>
        /// <para>The name of the image repository. If you reference a DataWorks official image, set this parameter to DataWorks Default.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>repo_name</para>
        /// </summary>
        [NameInMap("RepositoryName")]
        [Validation(Required=false)]
        public string RepositoryName { get; set; }

        /// <summary>
        /// <para>The sub-purpose of the image.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Supported")]
        [Validation(Required=false)]
        public CreateImageRequestSupported Supported { get; set; }
        public class CreateImageRequestSupported : TeaModel {
            /// <summary>
            /// <para>The sub-module of the image. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Scheduler: DataStudio.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Scheduler</para>
            /// </summary>
            [NameInMap("Module")]
            [Validation(Required=false)]
            public string Module { get; set; }

            /// <summary>
            /// <para>The list of task types supported by the image.</para>
            /// </summary>
            [NameInMap("TaskTypes")]
            [Validation(Required=false)]
            public List<string> TaskTypes { get; set; }

        }

    }

}
