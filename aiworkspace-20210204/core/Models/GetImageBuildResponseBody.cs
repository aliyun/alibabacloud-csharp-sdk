// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIWorkSpace20210204.Models
{
    public class GetImageBuildResponseBody : TeaModel {
        /// <summary>
        /// <para>The visibility of the image build.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("Accessibility")]
        [Validation(Required=false)]
        public string Accessibility { get; set; }

        /// <summary>
        /// <para>The build configuration, which specifies the content of the Dockerfile to be built.
        /// BuildType currently supports the following two types:
        ///  PackageInstallation: Installs software packages based on a specified image.
        ///  CustomDockerfile: Builds an image based on a custom Dockerfile.</para>
        /// </summary>
        [NameInMap("BuildConfig")]
        [Validation(Required=false)]
        public GetImageBuildResponseBodyBuildConfig BuildConfig { get; set; }
        public class GetImageBuildResponseBodyBuildConfig : TeaModel {
            /// <summary>
            /// <para>The image build method. A value of PackageInstallation indicates that software packages are installed on a specified base image. A value of CustomDockerfile indicates that an image is built by using a custom Dockerfile.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PackageInstallation</para>
            /// </summary>
            [NameInMap("BuildType")]
            [Validation(Required=false)]
            public string BuildType { get; set; }

            /// <summary>
            /// <para>The list of data sources.</para>
            /// </summary>
            [NameInMap("DataSources")]
            [Validation(Required=false)]
            public List<GetImageBuildResponseBodyBuildConfigDataSources> DataSources { get; set; }
            public class GetImageBuildResponseBodyBuildConfigDataSources : TeaModel {
                /// <summary>
                /// <para>The ID of the dataset in the workspace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d-************zbs</para>
                /// </summary>
                [NameInMap("DataSourceId")]
                [Validation(Required=false)]
                public string DataSourceId { get; set; }

                /// <summary>
                /// <para>The version of the dataset. If you specify this parameter, you must also specify DataSourceId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v1</para>
                /// </summary>
                [NameInMap("DataSourceVersion")]
                [Validation(Required=false)]
                public string DataSourceVersion { get; set; }

                /// <summary>
                /// <para>The read and write permissions for the mounted contextual build content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RO</para>
                /// </summary>
                [NameInMap("MountAccess")]
                [Validation(Required=false)]
                public string MountAccess { get; set; }

                /// <summary>
                /// <para>The mount path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/mnt/data/</para>
                /// </summary>
                [NameInMap("MountPath")]
                [Validation(Required=false)]
                public string MountPath { get; set; }

                /// <summary>
                /// <para>The custom dataset mount property. Currently, only OSS is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;fs.oss.download.thread.concurrency&quot;:&quot;10&quot;}</para>
                /// </summary>
                [NameInMap("Options")]
                [Validation(Required=false)]
                public string Options { get; set; }

                /// <summary>
                /// <para>The storage path, including the endpoint. This parameter is mutually exclusive with DataSourceId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://{bucket-name}.oss-{region}-internal.aliyuncs.com/{subPath}/</para>
                /// </summary>
                [NameInMap("Uri")]
                [Validation(Required=false)]
                public string Uri { get; set; }

            }

            /// <summary>
            /// <para>The content of the Dockerfile.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FROM ubuntu:18:04
            /// RUN pip3 install numpy==1.19.5</para>
            /// </summary>
            [NameInMap("Dockerfile")]
            [Validation(Required=false)]
            public string Dockerfile { get; set; }

            /// <summary>
            /// <para>The path of the Dockerfile, which is a relative path to the mounted context path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>docker/Dockerfile</para>
            /// </summary>
            [NameInMap("DockerfilePath")]
            [Validation(Required=false)]
            public string DockerfilePath { get; set; }

        }

        /// <summary>
        /// <para>The creator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678********</para>
        /// </summary>
        [NameInMap("Creator")]
        [Validation(Required=false)]
        public string Creator { get; set; }

        /// <summary>
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-11-04T06:22:02.000Z</para>
        /// </summary>
        [NameInMap("GmtCreateTime")]
        [Validation(Required=false)]
        public string GmtCreateTime { get; set; }

        /// <summary>
        /// <para>The time when the image build record was last updated, in ISO 8601 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-11-04T06:22:02.000Z</para>
        /// </summary>
        [NameInMap("GmtModifiedTime")]
        [Validation(Required=false)]
        public string GmtModifiedTime { get; set; }

        /// <summary>
        /// <para>The information about the custom image generated by the build, including the image name, description, URI, and labels.</para>
        /// </summary>
        [NameInMap("Image")]
        [Validation(Required=false)]
        public GetImageBuildResponseBodyImage Image { get; set; }
        public class GetImageBuildResponseBodyImage : TeaModel {
            /// <summary>
            /// <para>The description of the generated image in the workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Build test image</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The list of labels used to tag the image in the workspace. Each label consists of a key and a value.</para>
            /// </summary>
            [NameInMap("Labels")]
            [Validation(Required=false)]
            public List<GetImageBuildResponseBodyImageLabels> Labels { get; set; }
            public class GetImageBuildResponseBodyImageLabels : TeaModel {
                /// <summary>
                /// <para>The key of the image label, which identifies the name of the label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>key1</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the image label, which corresponds to the key in the same label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>value1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The display name of the generated image in the workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-v1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The full URI of the generated image in the target repository, including the repository domain name, namespace, repository name, and image version label (tag).</para>
            /// 
            /// <b>Example:</b>
            /// <para>user-test-registry-vpc.cn-wulanchabu.cr.aliyuncs.com/pai-test/pai-test:test-v1</para>
            /// </summary>
            [NameInMap("Uri")]
            [Validation(Required=false)]
            public string Uri { get; set; }

        }

        /// <summary>
        /// <para>The image build ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>build-****ks92</para>
        /// </summary>
        [NameInMap("ImageBuildId")]
        [Validation(Required=false)]
        public string ImageBuildId { get; set; }

        /// <summary>
        /// <para>The ID of the build task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlc-****ks92</para>
        /// </summary>
        [NameInMap("ImageBuildJobId")]
        [Validation(Required=false)]
        public string ImageBuildJobId { get; set; }

        /// <summary>
        /// <para>The name of the image build task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>build-my-image</para>
        /// </summary>
        [NameInMap("ImageBuildJobName")]
        [Validation(Required=false)]
        public string ImageBuildJobName { get; set; }

        /// <summary>
        /// <para>The user-defined tags for the image build job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;labelKey&quot;:&quot;labelValue&quot;}</para>
        /// </summary>
        [NameInMap("ImageBuildJobTags")]
        [Validation(Required=false)]
        public Dictionary<string, object> ImageBuildJobTags { get; set; }

        /// <summary>
        /// <para>The ID of the custom image generated by the build job in the PAI workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>image-4c62******53uor</para>
        /// </summary>
        [NameInMap("ImageId")]
        [Validation(Required=false)]
        public string ImageId { get; set; }

        /// <summary>
        /// <para>Specifies whether to overwrite the image tag.</para>
        /// </summary>
        [NameInMap("OverwriteImageTag")]
        [Validation(Required=false)]
        public bool? OverwriteImageTag { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>681192FB-<b><b>-</b></b>-****-*****C9E4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The runtime resources for the build task.</para>
        /// </summary>
        [NameInMap("Resource")]
        [Validation(Required=false)]
        public GetImageBuildResponseBodyResource Resource { get; set; }
        public class GetImageBuildResponseBodyResource : TeaModel {
            /// <summary>
            /// <para>The pay-as-you-go resource specification. You do not need to specify this parameter when you use subscription resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs.c6.large</para>
            /// </summary>
            [NameInMap("EcsSpec")]
            [Validation(Required=false)]
            public string EcsSpec { get; set; }

            /// <summary>
            /// <para>The resource configuration. You do not need to specify this parameter when you use pay-as-you-go resources.</para>
            /// </summary>
            [NameInMap("ResourceConfig")]
            [Validation(Required=false)]
            public GetImageBuildResponseBodyResourceResourceConfig ResourceConfig { get; set; }
            public class GetImageBuildResponseBodyResourceResourceConfig : TeaModel {
                /// <summary>
                /// <para>The number of CPU cores used by the image build task. For example, 4 indicates 4 cores.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("CPU")]
                [Validation(Required=false)]
                public string CPU { get; set; }

                /// <summary>
                /// <para>The memory capacity used by the image build task. For example, 8Gi indicates 8 GiB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8Gi</para>
                /// </summary>
                [NameInMap("Memory")]
                [Validation(Required=false)]
                public string Memory { get; set; }

            }

            /// <summary>
            /// <para>The resource quota ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>quota123434</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The resource type. Example: Lingjun.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Lingjun</para>
            /// </summary>
            [NameInMap("ResourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

        }

        /// <summary>
        /// <para>The target image service configuration.</para>
        /// </summary>
        [NameInMap("TargetRegistry")]
        [Validation(Required=false)]
        public GetImageBuildResponseBodyTargetRegistry TargetRegistry { get; set; }
        public class GetImageBuildResponseBodyTargetRegistry : TeaModel {
            /// <summary>
            /// <para>The ID of the Container Registry (ACR) Enterprise instance that stores the build output.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cri-**abcd</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The type of the target image service. A value of AcrEnterprise indicates Container Registry (ACR) Enterprise Edition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AcrEnterprise</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The user VPC information.</para>
        /// </summary>
        [NameInMap("UserVpc")]
        [Validation(Required=false)]
        public GetImageBuildResponseBodyUserVpc UserVpc { get; set; }
        public class GetImageBuildResponseBodyUserVpc : TeaModel {
            /// <summary>
            /// <para>The default route network interface egress.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eth1</para>
            /// </summary>
            [NameInMap("DefaultRoute")]
            [Validation(Required=false)]
            public string DefaultRoute { get; set; }

            /// <summary>
            /// <para>The extended CIDR blocks.</para>
            /// </summary>
            [NameInMap("ExtendedCidrs")]
            [Validation(Required=false)]
            public List<string> ExtendedCidrs { get; set; }

            /// <summary>
            /// <para>The security group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-abcdef**</para>
            /// </summary>
            [NameInMap("SecurityGroupId")]
            [Validation(Required=false)]
            public string SecurityGroupId { get; set; }

            /// <summary>
            /// <para>The vSwitch ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vs-abcdef**</para>
            /// </summary>
            [NameInMap("SwitchId")]
            [Validation(Required=false)]
            public string SwitchId { get; set; }

            /// <summary>
            /// <para>The VPC ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-abcdef**</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

        }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
