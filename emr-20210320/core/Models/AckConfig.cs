// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class AckConfig : TeaModel {
        /// <summary>
        /// <para>The ACK cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c82e6987e2961451182edacd74faf****</para>
        /// </summary>
        [NameInMap("AckInstanceId")]
        [Validation(Required=false)]
        public string AckInstanceId { get; set; }

        /// <summary>
        /// <para>annotations</para>
        /// </summary>
        [NameInMap("CustomAnnotations")]
        [Validation(Required=false)]
        public List<Tag> CustomAnnotations { get; set; }

        /// <summary>
        /// <para>label</para>
        /// </summary>
        [NameInMap("CustomLabels")]
        [Validation(Required=false)]
        public List<Tag> CustomLabels { get; set; }

        /// <summary>
        /// <para>The cloud disk size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("DataDiskSize")]
        [Validation(Required=false)]
        public int? DataDiskSize { get; set; }

        /// <summary>
        /// <para>The storage class.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alicloud-disk-essd</para>
        /// </summary>
        [NameInMap("DataDiskStorageClass")]
        [Validation(Required=false)]
        public string DataDiskStorageClass { get; set; }

        /// <summary>
        /// <para>The CPU limit for the pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("LimitCpu")]
        [Validation(Required=false)]
        public float? LimitCpu { get; set; }

        /// <summary>
        /// <para>The memory limit for the pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("LimitMemory")]
        [Validation(Required=false)]
        public float? LimitMemory { get; set; }

        /// <summary>
        /// <para>Specifies whether to mount the host cgroup.</para>
        /// </summary>
        [NameInMap("MountHostCgroup")]
        [Validation(Required=false)]
        public bool? MountHostCgroup { get; set; }

        /// <summary>
        /// <para>The ACK namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("Namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The node affinity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>requiredDuringSchedulingIgnoredDuringExecution:
        ///   nodeSelectorTerms:</para>
        /// <list type="bullet">
        /// <item><description>matchExpressions:<list type="bullet">
        /// <item><description>key: disktype
        /// operator: In
        /// values:<list type="bullet">
        /// <item><description>ssd</description></item>
        /// <item><description>nvme</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("NodeAffinity")]
        [Validation(Required=false)]
        public string NodeAffinity { get; set; }

        /// <summary>
        /// <para>The node selectors for ACK.</para>
        /// </summary>
        [NameInMap("NodeSelectors")]
        [Validation(Required=false)]
        public List<Tag> NodeSelectors { get; set; }

        /// <summary>
        /// <para>The pod affinity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>requiredDuringSchedulingIgnoredDuringExecution:</para>
        /// <list type="bullet">
        /// <item><description>labelSelector:
        ///   matchExpressions:<list type="bullet">
        /// <item><description>key: app
        /// operator: In
        /// values:<list type="bullet">
        /// <item><description>nginx
        /// topologyKey: kubernetes.io/hostname</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("PodAffinity")]
        [Validation(Required=false)]
        public string PodAffinity { get; set; }

        /// <summary>
        /// <para>The pod anti-affinity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>requiredDuringSchedulingIgnoredDuringExecution:</para>
        /// <list type="bullet">
        /// <item><description>labelSelector:
        ///   matchExpressions:<list type="bullet">
        /// <item><description>key: app
        /// operator: In
        /// values:<list type="bullet">
        /// <item><description>nginx
        /// topologyKey: kubernetes.io/hostname</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("PodAntiAffinity")]
        [Validation(Required=false)]
        public string PodAntiAffinity { get; set; }

        /// <summary>
        /// <para>The pre-start command.</para>
        /// </summary>
        [NameInMap("PreStartCommand")]
        [Validation(Required=false)]
        public List<string> PreStartCommand { get; set; }

        /// <summary>
        /// <para>The cloud storage claims.</para>
        /// </summary>
        [NameInMap("Pvcs")]
        [Validation(Required=false)]
        public List<AckConfigPvcs> Pvcs { get; set; }
        public class AckConfigPvcs : TeaModel {
            /// <summary>
            /// <para>The cloud disk size.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("DataDiskSize")]
            [Validation(Required=false)]
            public long? DataDiskSize { get; set; }

            /// <summary>
            /// <para>The storage class.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alicloud-disk-essd</para>
            /// </summary>
            [NameInMap("DataDiskStorageClass")]
            [Validation(Required=false)]
            public string DataDiskStorageClass { get; set; }

            /// <summary>
            /// <para>The PVC name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>disk-essd</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The mount path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/data</para>
            /// </summary>
            [NameInMap("Path")]
            [Validation(Required=false)]
            public string Path { get; set; }

        }

        /// <summary>
        /// <para>The CPU request for the pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RequestCpu")]
        [Validation(Required=false)]
        public float? RequestCpu { get; set; }

        /// <summary>
        /// <para>The memory request for the pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("RequestMemory")]
        [Validation(Required=false)]
        public float? RequestMemory { get; set; }

        /// <summary>
        /// <para>The taint tolerations for ACK nodes.</para>
        /// </summary>
        [NameInMap("Tolerations")]
        [Validation(Required=false)]
        public List<Toleration> Tolerations { get; set; }

        /// <summary>
        /// <para>The volume mounts.</para>
        /// </summary>
        [NameInMap("VolumeMounts")]
        [Validation(Required=false)]
        public List<AckConfigVolumeMounts> VolumeMounts { get; set; }
        public class AckConfigVolumeMounts : TeaModel {
            /// <summary>
            /// <para>The volume name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>host-cgroup-root</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The mount path in the container.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/sys/fs/cgroup/cpu,cpuacct</para>
            /// </summary>
            [NameInMap("Path")]
            [Validation(Required=false)]
            public string Path { get; set; }

        }

        /// <summary>
        /// <para>The volume definitions.</para>
        /// </summary>
        [NameInMap("Volumes")]
        [Validation(Required=false)]
        public List<AckConfigVolumes> Volumes { get; set; }
        public class AckConfigVolumes : TeaModel {
            /// <summary>
            /// <para>The volume name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>host-cgroup-root</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The source path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/sys/fs/cgroup/cpu,cpuacct/offline.slice</para>
            /// </summary>
            [NameInMap("Path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>type</para>
            /// 
            /// <b>Example:</b>
            /// <para>Directory</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

    }

}
