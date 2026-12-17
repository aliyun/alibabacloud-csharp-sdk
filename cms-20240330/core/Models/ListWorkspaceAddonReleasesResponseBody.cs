// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListWorkspaceAddonReleasesResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination token for the next page. An empty value indicates that no more pages are available. The example shows only the format. Do not construct the value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDowLjE2NS4w</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The add-on releases on the current page. To query the next page, use the nextToken value in the response.</para>
        /// </summary>
        [NameInMap("releases")]
        [Validation(Required=false)]
        public List<ListWorkspaceAddonReleasesResponseBodyReleases> Releases { get; set; }
        public class ListWorkspaceAddonReleasesResponseBodyReleases : TeaModel {
            /// <summary>
            /// <para>The name of the add-on installed by this release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud-acs-ecs-monitor</para>
            /// </summary>
            [NameInMap("addonName")]
            [Validation(Required=false)]
            public string AddonName { get; set; }

            /// <summary>
            /// <para>The ID of the entity group used by this release to deliver data. The primary release and sub-releases installed in the same batch share this entity group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eg-c61103c012345678</para>
            /// </summary>
            [NameInMap("entityGroupId")]
            [Validation(Required=false)]
            public string EntityGroupId { get; set; }

            /// <summary>
            /// <para>The statements used to query the workspace EntityStore and retrieve connected entities. Only queries that match the entity type bound to the add-on in the current environment are retained. This field is empty if no type is bound or the group does not contain this type.</para>
            /// </summary>
            [NameInMap("entityQueries")]
            [Validation(Required=false)]
            public List<ListWorkspaceAddonReleasesResponseBodyReleasesEntityQueries> EntityQueries { get; set; }
            public class ListWorkspaceAddonReleasesResponseBodyReleasesEntityQueries : TeaModel {
                /// <summary>
                /// <para>The cloud service entity type corresponding to this query, which is the same as the entity type bound to the add-on in the current environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs.ecs.instance</para>
                /// </summary>
                [NameInMap("entityType")]
                [Validation(Required=false)]
                public string EntityType { get; set; }

                /// <summary>
                /// <para>The Search Processing Language (SPL) query for this entity type. Filter conditions are retained in this statement.</para>
                /// 
                /// <b>Example:</b>
                /// <para>.entity with(type=&quot;acs.ecs.instance&quot;)</para>
                /// </summary>
                [NameInMap("spl")]
                [Validation(Required=false)]
                public string Spl { get; set; }

            }

            /// <summary>
            /// <para>The environment type to which this release belongs, which is the same as the envType in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Cloud</para>
            /// </summary>
            [NameInMap("envType")]
            [Validation(Required=false)]
            public string EnvType { get; set; }

            /// <summary>
            /// <para>The ID of the integration policy used to install this release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env-0123456789abcdef</para>
            /// </summary>
            [NameInMap("policyId")]
            [Validation(Required=false)]
            public string PolicyId { get; set; }

            /// <summary>
            /// <para>The region where the release resides, which is the same as the endpoint region of this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The unique identifier of the add-on release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a1b2c3d4-e5f6-7890-abcd-ef1234567890</para>
            /// </summary>
            [NameInMap("releaseId")]
            [Validation(Required=false)]
            public string ReleaseId { get; set; }

            /// <summary>
            /// <para>The name of the add-on release.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cloud-acs-ecs-monitor</para>
            /// </summary>
            [NameInMap("releaseName")]
            [Validation(Required=false)]
            public string ReleaseName { get; set; }

            /// <summary>
            /// <para>The installation result. Ready indicates that the release is ready. NotReady indicates that the release is not ready.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ready</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The storage instances associated with this release.</para>
            /// </summary>
            [NameInMap("storages")]
            [Validation(Required=false)]
            public List<ListWorkspaceAddonReleasesResponseBodyReleasesStorages> Storages { get; set; }
            public class ListWorkspaceAddonReleasesResponseBodyReleasesStorages : TeaModel {
                /// <summary>
                /// <para>The API version of the storage resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>o11y.aliyun.dev/v1alpha1</para>
                /// </summary>
                [NameInMap("apiVersion")]
                [Validation(Required=false)]
                public string ApiVersion { get; set; }

                /// <summary>
                /// <para>The kind of the storage resource. The value is fixed as StorageRequirement.</para>
                /// 
                /// <b>Example:</b>
                /// <para>StorageRequirement</para>
                /// </summary>
                [NameInMap("kind")]
                [Validation(Required=false)]
                public string Kind { get; set; }

                /// <summary>
                /// <para>The name and namespace of the storage resource.</para>
                /// </summary>
                [NameInMap("metadata")]
                [Validation(Required=false)]
                public ListWorkspaceAddonReleasesResponseBodyReleasesStoragesMetadata Metadata { get; set; }
                public class ListWorkspaceAddonReleasesResponseBodyReleasesStoragesMetadata : TeaModel {
                    /// <summary>
                    /// <para>The name of the storage resource.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>storage-prometheus</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The namespace of the storage resource.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>default</para>
                    /// </summary>
                    [NameInMap("namespace")]
                    [Validation(Required=false)]
                    public string Namespace { get; set; }

                }

                /// <summary>
                /// <para>The expected storage type, sharing scope, region, and instance.</para>
                /// </summary>
                [NameInMap("spec")]
                [Validation(Required=false)]
                public ListWorkspaceAddonReleasesResponseBodyReleasesStoragesSpec Spec { get; set; }
                public class ListWorkspaceAddonReleasesResponseBodyReleasesStoragesSpec : TeaModel {
                    /// <summary>
                    /// <para>The entity ID when narrowed down to a single entity. This field is empty if no entity is specified.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>i-bp1example</para>
                    /// </summary>
                    [NameInMap("entityId")]
                    [Validation(Required=false)]
                    public string EntityId { get; set; }

                    /// <summary>
                    /// <para>The specified storage instance. For the Prometheus type, this is the Prometheus instance ID. For the log type, this is the LogStore name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>prom-0123456789abcdef</para>
                    /// </summary>
                    [NameInMap("instance")]
                    [Validation(Required=false)]
                    public string Instance { get; set; }

                    /// <summary>
                    /// <para>The display name of the storage instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>workspace-prometheus</para>
                    /// </summary>
                    [NameInMap("instanceName")]
                    [Validation(Required=false)]
                    public string InstanceName { get; set; }

                    /// <summary>
                    /// <para>The project to which the logs or metrics belong.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cms-project</para>
                    /// </summary>
                    [NameInMap("project")]
                    [Validation(Required=false)]
                    public string Project { get; set; }

                    /// <summary>
                    /// <para>The region where the storage instance resides.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-hangzhou</para>
                    /// </summary>
                    [NameInMap("region")]
                    [Validation(Required=false)]
                    public string Region { get; set; }

                    /// <summary>
                    /// <para>The sharing scope of the storage. Valid values: Environment, Region, Workspace, and Custom. Policy and Environment are both shared at the environment level.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Workspace</para>
                    /// </summary>
                    [NameInMap("shareScope")]
                    [Validation(Required=false)]
                    public string ShareScope { get; set; }

                    /// <summary>
                    /// <para>The storage type. Common values include Prometheus, LogStore, TraceStore, EventStore, EntityStore, ApmStore, and PrometheusCluster.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Prometheus</para>
                    /// </summary>
                    [NameInMap("storageType")]
                    [Validation(Required=false)]
                    public string StorageType { get; set; }

                    /// <summary>
                    /// <para>The ID of the Alibaba Cloud account to which the storage belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1234567890123456</para>
                    /// </summary>
                    [NameInMap("userId")]
                    [Validation(Required=false)]
                    public string UserId { get; set; }

                    /// <summary>
                    /// <para>The name of the workspace to which the storage belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>default</para>
                    /// </summary>
                    [NameInMap("workspace")]
                    [Validation(Required=false)]
                    public string Workspace { get; set; }

                }

                /// <summary>
                /// <para>The actual status of the storage instance, including the instance ID, project, and access endpoints.</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public ListWorkspaceAddonReleasesResponseBodyReleasesStoragesStatus Status { get; set; }
                public class ListWorkspaceAddonReleasesResponseBodyReleasesStoragesStatus : TeaModel {
                    /// <summary>
                    /// <para>The actual storage instance ID. For the Prometheus type, this is the Prometheus instance ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>prom-0123456789abcdef</para>
                    /// </summary>
                    [NameInMap("instanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    /// <summary>
                    /// <para>The public network access endpoint of the storage instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://cn-hangzhou.arms.aliyuncs.com">https://cn-hangzhou.arms.aliyuncs.com</a></para>
                    /// </summary>
                    [NameInMap("interURL")]
                    [Validation(Required=false)]
                    public string InterURL { get; set; }

                    /// <summary>
                    /// <para>The internal network access endpoint of the storage instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://cn-hangzhou-intranet.arms.aliyuncs.com">https://cn-hangzhou-intranet.arms.aliyuncs.com</a></para>
                    /// </summary>
                    [NameInMap("intraURL")]
                    [Validation(Required=false)]
                    public string IntraURL { get; set; }

                    /// <summary>
                    /// <para>The name of the storage status record.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>storage-prometheus</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The actual project to which data is written.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cms-project</para>
                    /// </summary>
                    [NameInMap("project")]
                    [Validation(Required=false)]
                    public string Project { get; set; }

                    /// <summary>
                    /// <para>The name of the Prometheus metric store. This field is empty for non-Prometheus storage.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>metricstore-example</para>
                    /// </summary>
                    [NameInMap("promMetricStore")]
                    [Validation(Required=false)]
                    public string PromMetricStore { get; set; }

                    /// <summary>
                    /// <para>The region where the actual storage instance resides.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cn-hangzhou</para>
                    /// </summary>
                    [NameInMap("region")]
                    [Validation(Required=false)]
                    public string Region { get; set; }

                    /// <summary>
                    /// <para>The actual storage type, which uses the same set of values as spec.storageType.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Prometheus</para>
                    /// </summary>
                    [NameInMap("storageType")]
                    [Validation(Required=false)]
                    public string StorageType { get; set; }

                    /// <summary>
                    /// <para>The name of the workspace to which the actual storage belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>default</para>
                    /// </summary>
                    [NameInMap("workspace")]
                    [Validation(Required=false)]
                    public string Workspace { get; set; }

                }

            }

            /// <summary>
            /// <para>The name of the workspace to which this release belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate server-side requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of releases that meet the query conditions, including those on subsequent pages that have not been returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
