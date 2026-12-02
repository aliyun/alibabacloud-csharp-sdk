// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class DescribeClusterNodePoolDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>インテリジェント管理構成。</para>
        /// </summary>
        [NameInMap("auto_mode")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyAutoMode AutoMode { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyAutoMode : TeaModel {
            /// <summary>
            /// <para>インテリジェント管理が有効かどうかを示します。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

        }

        /// <summary>
        /// <para>ノードプールの auto scaling 構成。</para>
        /// </summary>
        [NameInMap("auto_scaling")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyAutoScaling AutoScaling { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyAutoScaling : TeaModel {
            /// <summary>
            /// <para>Elastic IP (EIP) のピーク帯域幅。有効な値: 1～100。単位: Mbit/s。</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("eip_bandwidth")]
            [Validation(Required=false)]
            public long? EipBandwidth { get; set; }

            /// <summary>
            /// <para>EIP の課金方法。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><c>PayByBandwidth</c>: 帯域幅課金。</description></item>
            /// <item><description><c>PayByTraffic</c>: データ転送量課金。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PayByBandwidth</para>
            /// </summary>
            [NameInMap("eip_internet_charge_type")]
            [Validation(Required=false)]
            public string EipInternetChargeType { get; set; }

            /// <summary>
            /// <para>auto scaling を有効にするかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><c>true</c>: ノードプールの auto scaling を有効にします。クラスターの容量計画がアプリケーション Pod のスケジューリング要件を満たせない場合、ACK は設定されたインスタンスの最小値と最大値に基づいてノードリソースを自動的にスケーリングします。Kubernetes 1.24 以降のクラスターでは、ジャストインタイム弾力性がデフォルトで有効になります。Kubernetes 1.24 より前のクラスターでは、auto scaling がデフォルトで有効になります。詳細については、「<a href="https://help.aliyun.com/document_detail/2746785.html">ノードの auto scaling</a>」を参照してください。</description></item>
            /// <item><description><c>false</c>: auto scaling を無効にします。ACK は、設定された期待ノード数に基づいてノードプール内のノード数を調整し、常にノード数を期待値に維持します。
            /// このパラメーターが false にセットされている場合、<c>auto_scaling</c> 内の他の構成パラメーターは効果を発揮しません。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>EIP をバインドするかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><c>true</c>: EIP をバインドします。</description></item>
            /// <item><description><c>false</c>: EIP をバインドしません。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("is_bond_eip")]
            [Validation(Required=false)]
            public bool? IsBondEip { get; set; }

            /// <summary>
            /// <para>既存のインスタンスを除く、ノードプール内のスケーラブルなインスタンスの最大値。</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("max_instances")]
            [Validation(Required=false)]
            public long? MaxInstances { get; set; }

            /// <summary>
            /// <para>既存のインスタンスを除く、ノードプール内のスケーラブルなインスタンスの最小値。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("min_instances")]
            [Validation(Required=false)]
            public long? MinInstances { get; set; }

            /// <summary>
            /// <para>ノードプール内でのスケールアウトの優先ポリシー。有効な値: byInstanceType (ノードプールに渡されたインスタンスタイプの注文に基づいてスケールアウトします。ランクが高いほど優先度が高くなります)、byInstanceTypeFamily (ノードプールに渡されたインスタンスファミリーの注文に基づいてスケールアウトします。ランクが高いほど優先度が高くなります)、および none (優先ソートは実行されず、auto scaling コンポーネントがオンデマンドでインスタンスを選択します)。空の値または none は、優先ソートが実行されず、auto scaling コンポーネントがオンデマンドでインスタンスを選択することを示します。</para>
            /// 
            /// <b>Example:</b>
            /// <para>byInstanceType</para>
            /// </summary>
            [NameInMap("priority_policy")]
            [Validation(Required=false)]
            public string PriorityPolicy { get; set; }

            /// <summary>
            /// <para>ノードプールレベルのスケールダウン構成。この構成は scaling_config_enabled が true にセットされている場合にのみ効果を発揮します。指定されていないサブフィールドは、auto scaling コンポーネントのグローバル構成を継承します。</para>
            /// </summary>
            [NameInMap("scaling_config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyAutoScalingScalingConfig ScalingConfig { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyAutoScalingScalingConfig : TeaModel {
                /// <summary>
                /// <para>GPU ノードの低使用率しきい値。有効な値: [0,1]。指定されていない場合、グローバルの --scale-down-gpu-utilization-threshold 値が継承されます。</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.3</para>
                /// </summary>
                [NameInMap("gpu_utilization_threshold")]
                [Validation(Required=false)]
                public string GpuUtilizationThreshold { get; set; }

                /// <summary>
                /// <para>このノードプールのスケールダウンを有効にするかどうかを指定します。指定されていない場合、グローバルの --scale-down-enabled 値が継承されます。</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("scale_down_enabled")]
                [Validation(Required=false)]
                public bool? ScaleDownEnabled { get; set; }

                /// <summary>
                /// <para>ノードがスケールダウンされるまでに継続的に低使用率である持続時間。10m や 1h などの Go の duration 構文を使用します。指定されていない場合、グローバルの --scale-down-unneeded-time 値が継承されます。</para>
                /// 
                /// <b>Example:</b>
                /// <para>10m</para>
                /// </summary>
                [NameInMap("unneeded_duration")]
                [Validation(Required=false)]
                public string UnneededDuration { get; set; }

                /// <summary>
                /// <para>標準ノードの低使用率しきい値。有効な値: [0,1]。指定されていない場合、グローバルの --scale-down-utilization-threshold 値が継承されます。</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.5</para>
                /// </summary>
                [NameInMap("utilization_threshold")]
                [Validation(Required=false)]
                public string UtilizationThreshold { get; set; }

            }

            /// <summary>
            /// <para>ノードプールレベルのスケーリング構成を有効にするかどうかを指定します。このパラメーターは scaling_config にのみ適用されます。</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("scaling_config_enabled")]
            [Validation(Required=false)]
            public bool? ScalingConfigEnabled { get; set; }

            /// <summary>
            /// <para>auto scaling タイプ。auto scaling インスタンスタイプによって分類されます。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><c>cpu</c>: スタンダードインスタンス。</description></item>
            /// <item><description><c>gpu</c>: GPU アクセラレーションインスタンス。</description></item>
            /// <item><description><c>gpushare</c>: 共有 GPU インスタンス。</description></item>
            /// <item><description><c>spot</c>: スポットインスタンス。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cpu</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>Lingjun ノードグループ情報 (フォーマット)。</para>
        /// </summary>
        [NameInMap("eflo_node_group")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyEfloNodeGroup EfloNodeGroup { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyEfloNodeGroup : TeaModel {
            /// <summary>
            /// <para>Lingjun ノードプールで自動追加が有効かどうかを示します。</para>
            /// </summary>
            [NameInMap("auto_attach_enabled")]
            [Validation(Required=false)]
            public bool? AutoAttachEnabled { get; set; }

            /// <summary>
            /// <para>Lingjun クラスターの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>i113790071760688002461</para>
            /// </summary>
            [NameInMap("cluster_id")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>Lingjun グループの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>i128147721760688002463</para>
            /// </summary>
            [NameInMap("group_id")]
            [Validation(Required=false)]
            public string GroupId { get; set; }

            /// <summary>
            /// <para>Lingjun ノードプールで使用される作業 RAM ロール。</para>
            /// </summary>
            [NameInMap("worker_ram_role_name")]
            [Validation(Required=false)]
            public string WorkerRamRoleName { get; set; }

        }

        /// <summary>
        /// <para>Pod ネットワークモードでホストネットワークモードを使用するかどうかを指定します。</para>
        /// <list type="bullet">
        /// <item><description>true: ホストネットワーク。Pod はホストのネットワークスタックを直接使用し、ホストと IP アドレスおよびポートを共有します。</description></item>
        /// <item><description>false: コンテナネットワーク。Pod は独立したネットワークスタックを持ち、ホストのネットワークポートを占有しません。</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("host_network")]
        [Validation(Required=false)]
        public bool? HostNetwork { get; set; }

        /// <summary>
        /// <para><b>[非推奨]</b></para>
        /// <para>エッジノードプールのネットワーク関連の構成。この値は、タイプが edge のノードプールに対してのみ意味を持ちます。</para>
        /// </summary>
        [NameInMap("interconnect_config")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyInterconnectConfig InterconnectConfig { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyInterconnectConfig : TeaModel {
            /// <summary>
            /// <para><b>[非推奨]</b></para>
            /// <para>エッジ最適化ノードプールのネットワーク帯域幅 (Mbit/s)。</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("bandwidth")]
            [Validation(Required=false)]
            public long? Bandwidth { get; set; }

            /// <summary>
            /// <para><b>[非推奨]</b></para>
            /// <para>エッジ最適化ノードプールにアタッチされた Cloud Connect Network (CCN) のインスタンス ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>ccn-qm5i0i0q9yi*******</para>
            /// </summary>
            [NameInMap("ccn_id")]
            [Validation(Required=false)]
            public string CcnId { get; set; }

            /// <summary>
            /// <para><b>[非推奨]</b></para>
            /// <para>エッジ最適化ノードプールにバインドされた CCN インスタンスのリージョン。</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("ccn_region_id")]
            [Validation(Required=false)]
            public string CcnRegionId { get; set; }

            /// <summary>
            /// <para><b>[非推奨]</b></para>
            /// <para>エッジ最適化ノードプールにアタッチされた Cloud Enterprise Network (CEN) のインスタンス ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>cen-ey9k9nfhz0f*******</para>
            /// </summary>
            [NameInMap("cen_id")]
            [Validation(Required=false)]
            public string CenId { get; set; }

            /// <summary>
            /// <para><b>[非推奨]</b></para>
            /// <para>エッジ最適化ノードプールのサブスクリプション期間 (月)。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("improved_period")]
            [Validation(Required=false)]
            public string ImprovedPeriod { get; set; }

        }

        /// <summary>
        /// <para>エッジノードプールのネットワークタイプ。このパラメーターは、タイプが edge のノードプールに対してのみ有効です。有効な値:</para>
        /// <list type="bullet">
        /// <item><description>basic: パブリックネットワーク。クラウドノードプール内のノードは、パブリックネットワーク経由でクラウドノードと対話します。クラウドノードプール内のアプリケーションは、クラウド VPC の内部ネットワークに直接アクセスできません。</description></item>
        /// <item><description>private: 非公開ネットワーク。クラウドノードプール内のノードは、Express Connect 回線、VPN、または CEN を介してクラウドとオンプレミスネットワークを接続します。これにより、クラウドエッジ間の通信品質が向上し、より効果的なセキュリティ保証が提供されます。</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>basic</para>
        /// </summary>
        [NameInMap("interconnect_mode")]
        [Validation(Required=false)]
        public string InterconnectMode { get; set; }

        /// <summary>
        /// <para>エッジノードプール内のノードがレイヤー 3 ネットワーク経由で相互に通信する作業ができるかどうかを示します。</para>
        /// <list type="bullet">
        /// <item><description>true: 接続済み。ノードプール内のすべてのノードがレイヤー 3 ネットワーク経由で相互に通信できます。</description></item>
        /// <item><description>false: 切断済み。ノードプール内のすべてのノードはレイヤー 3 ネットワーク経由で相互に通信できません。</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("intranet")]
        [Validation(Required=false)]
        public bool? Intranet { get; set; }

        /// <summary>
        /// <para>クラスター関連の構成。</para>
        /// </summary>
        [NameInMap("kubernetes_config")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyKubernetesConfig KubernetesConfig { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyKubernetesConfig : TeaModel {
            /// <summary>
            /// <para>ECS ノードに CloudMonitor をインストールするかどうかを指定します。インストール後、CloudMonitor コンソールで作成された ECS インスタンスのモニタリング情報のビューを確認できます。推奨。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: ECS ノードに CloudMonitor をインストールします。</description></item>
            /// <item><description>false: ECS ノードに CloudMonitor をインストールしません。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("cms_enabled")]
            [Validation(Required=false)]
            public bool? CmsEnabled { get; set; }

            /// <summary>
            /// <para>ノードの CPU 管理ポリシー。クラスターバージョンが 1.12.6 以降の場合、次の 2 つのポリシーがサポートされています。</para>
            /// <list type="bullet">
            /// <item><description>static: 静的ポリシー。ノード上の特定のリソース特性を持つ Pod の CPU アフィニティと排他性を強化できます。</description></item>
            /// <item><description>none: 既存のデフォルト CPU アフィニティスキームが有効であることを示します。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("cpu_policy")]
            [Validation(Required=false)]
            public string CpuPolicy { get; set; }

            /// <summary>
            /// <para>ノードのタグ。</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public List<Tag> Labels { get; set; }

            /// <summary>
            /// <para>カスタムノード名。</para>
            /// <para>ノード名は、プレフィックス + ノード IP アドレスの部分文字列 + サフィックスの 3 つの部分で構成されます。</para>
            /// <list type="bullet">
            /// <item><description>プレフィックスとサフィックスは、ドット (.) で区切られた 1 つ以上の部分で構成できます。各部分には、小文字、数字、ハイフン (-) を含めることができます。ノード名は、小文字または数字で始まり、小文字または数字で終わる必要があります。</description></item>
            /// <item><description>IP アドレスの部分文字列の長さは、ノード IP アドレスの末尾から切り捨てられる桁数を指します。有効な値: 5 ～ 12。</description></item>
            /// </list>
            /// <para>たとえば、ノード IP アドレスが 192.168.0.55 で、指定されたプレフィックスが aliyun.com、IP アドレスの部分文字列の長さが 5、サフィックスが test の場合、ノード名は aliyun.com00055test になります。</para>
            /// 
            /// <b>Example:</b>
            /// <para>aliyun.com192.XX.YY.55test</para>
            /// </summary>
            [NameInMap("node_name_mode")]
            [Validation(Required=false)]
            public string NodeNameMode { get; set; }

            /// <summary>
            /// <para>ノードプールの事前カスタムデータ。ノードの初期化前に実行されるスクリプトを指します。詳細については、「<a href="https://help.aliyun.com/document_detail/49121.html">インスタンスユーザーデータの生成</a>」を参照してください。</para>
            /// 
            /// <b>Example:</b>
            /// <para>dGhpcyBpcyBhIGV4YW1wbGU</para>
            /// </summary>
            [NameInMap("pre_user_data")]
            [Validation(Required=false)]
            public string PreUserData { get; set; }

            /// <summary>
            /// <para>コンテナランタイムの名前。ACK は次の 3 つのコンテナランタイムをサポートしています。</para>
            /// <list type="bullet">
            /// <item><description>containerd: 推奨。すべてのクラスターバージョンでサポートされています。</description></item>
            /// <item><description>Sandboxed-Container.runv: より高い隔離を提供するサンドボックスコンテナ。バージョン 1.31 以前のクラスターでサポートされています。</description></item>
            /// <item><description>docker: 保守終了。バージョン 1.22 以前のクラスターでサポートされています。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>containerd</para>
            /// </summary>
            [NameInMap("runtime")]
            [Validation(Required=false)]
            public string Runtime { get; set; }

            /// <summary>
            /// <para>コンテナランタイムのバージョン。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.6.38</para>
            /// </summary>
            [NameInMap("runtime_version")]
            [Validation(Required=false)]
            public string RuntimeVersion { get; set; }

            /// <summary>
            /// <para>ノードの Taint 情報。Taint と Toleration は連携して機能し、Pod が不適切なノードにスケジューリングされたりエビクションされたりするのを防ぎます。詳細については、「<a href="https://kubernetes.io/zh/docs/concepts/scheduling-eviction/taint-and-toleration/">Taint と Toleration</a>」を参照してください。</para>
            /// </summary>
            [NameInMap("taints")]
            [Validation(Required=false)]
            public List<Taint> Taints { get; set; }

            /// <summary>
            /// <para>スケールアウト後にノードがスケジュール不可になるかどうかを指定します。</para>
            /// <list type="bullet">
            /// <item><description><para>true: スケジュール不可。</para>
            /// </description></item>
            /// <item><description><para>false: スケジュール可能。</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("unschedulable")]
            [Validation(Required=false)]
            public bool? Unschedulable { get; set; }

            /// <summary>
            /// <para>ノードプールのカスタムデータ。ノードの初期化後に実行されるスクリプトを指します。詳細については、「<a href="https://help.aliyun.com/document_detail/49121.html">インスタンスユーザーデータの生成</a>」を参照してください。</para>
            /// 
            /// <b>Example:</b>
            /// <para>IyEvYmluL3NoCmVjaG8gIkhlbGxvIEFDSyEi</para>
            /// </summary>
            [NameInMap("user_data")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

        /// <summary>
        /// <para>マネージドノードプールの構成。</para>
        /// </summary>
        [NameInMap("management")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyManagement Management { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyManagement : TeaModel {
            /// <summary>
            /// <para>ノードの自動修復のために Elastic Compute Service (ECS) の障害検出を有効にするかどうかを指定します。</para>
            /// </summary>
            [NameInMap("auto_fault_diagnosis")]
            [Validation(Required=false)]
            public bool? AutoFaultDiagnosis { get; set; }

            /// <summary>
            /// <para>自動修復を有効にするかどうかを指定します。このパラメーターは、enable が true に設定されている場合にのみ効果を発揮します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: 自動修復を有効にします。</description></item>
            /// <item><description>false: 自動修復を無効にします。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("auto_repair")]
            [Validation(Required=false)]
            public bool? AutoRepair { get; set; }

            /// <summary>
            /// <para>ノードの自動修復ポリシー。</para>
            /// </summary>
            [NameInMap("auto_repair_policy")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyManagementAutoRepairPolicy AutoRepairPolicy { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyManagementAutoRepairPolicy : TeaModel {
                /// <summary>
                /// <para>ノードの修復に手動での承認が必要かどうかを指定します。</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("approval_required")]
                [Validation(Required=false)]
                public bool? ApprovalRequired { get; set; }

                /// <summary>
                /// <para>自動修復ポリシーの ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>r-xxxxxxxxxx</para>
                /// </summary>
                [NameInMap("auto_repair_policy_id")]
                [Validation(Required=false)]
                public string AutoRepairPolicyId { get; set; }

                /// <summary>
                /// <para>ノードプール内に多数の異常なノードが存在する場合に同時に修復できるノードの最大数または割合。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("max_parallel_repairing_nodes")]
                [Validation(Required=false)]
                public string MaxParallelRepairingNodes { get; set; }

                /// <summary>
                /// <para>自動修復のサーキットブレーカーしきい値。失敗したノードの数または割合がこのしきい値を超えると、自動修復プロセスはサーキットブレーカー状態に入り、新しい自動修復アクションの開始を停止します。</para>
                /// 
                /// <b>Example:</b>
                /// <para>10%</para>
                /// </summary>
                [NameInMap("max_unhealthy_nodes_threshold")]
                [Validation(Required=false)]
                public string MaxUnhealthyNodesThreshold { get; set; }

                /// <summary>
                /// <para>ノードの再起動を許可するかどうかを指定します。このパラメーターは、auto_repair が true に設定されている場合にのみ効果を発揮します。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>true: ノードの再起動を許可します。</description></item>
                /// <item><description>false: ノードの再起動を許可しません。</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("restart_node")]
                [Validation(Required=false)]
                public bool? RestartNode { get; set; }

            }

            /// <summary>
            /// <para>ノードを自動的にスペックアップするかどうかを指定します。このパラメーターは、enable が true に設定されている場合にのみ効果を発揮します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: 自動スペックアップを有効にします。</description></item>
            /// <item><description>false: 自動スペックアップを無効にします。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("auto_upgrade")]
            [Validation(Required=false)]
            public bool? AutoUpgrade { get; set; }

            /// <summary>
            /// <para>自動スペックアップポリシー。</para>
            /// </summary>
            [NameInMap("auto_upgrade_policy")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyManagementAutoUpgradePolicy AutoUpgradePolicy { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyManagementAutoUpgradePolicy : TeaModel {
                /// <summary>
                /// <para>kubelet の自動スペックアップを許可するかどうかを指定します。このパラメーターは、auto_upgrade が true に設定されている場合にのみ効果を発揮します。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>true: kubelet の自動スペックアップを許可します。</description></item>
                /// <item><description>false: kubelet の自動スペックアップを許可しません。</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("auto_upgrade_kubelet")]
                [Validation(Required=false)]
                public bool? AutoUpgradeKubelet { get; set; }

            }

            /// <summary>
            /// <para>Common Vulnerabilities and Exposures (CVE) を自動的に修復するかどうかを指定します。このパラメーターは、enable が true に設定されている場合にのみ効果を発揮します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: CVE を自動的に修復します。</description></item>
            /// <item><description>false: CVE を自動的に修復しません。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("auto_vul_fix")]
            [Validation(Required=false)]
            public bool? AutoVulFix { get; set; }

            /// <summary>
            /// <para>CVE を自動的に修復するためのポリシー。</para>
            /// </summary>
            [NameInMap("auto_vul_fix_policy")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyManagementAutoVulFixPolicy AutoVulFixPolicy { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyManagementAutoVulFixPolicy : TeaModel {
                /// <summary>
                /// <para>脆弱性修復中に除外するパッケージ。</para>
                /// 
                /// <b>Example:</b>
                /// <para>kernel</para>
                /// </summary>
                [NameInMap("exclude_packages")]
                [Validation(Required=false)]
                public string ExcludePackages { get; set; }

                /// <summary>
                /// <para>ノードの再起動を許可するかどうかを指定します。このパラメーターは、auto_vul_fix が true に設定されている場合にのみ効果を発揮します。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>true: ノードの再起動を許可します。</description></item>
                /// <item><description>false: ノードの再起動を許可しません。</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("restart_node")]
                [Validation(Required=false)]
                public bool? RestartNode { get; set; }

                /// <summary>
                /// <para>自動修復が許可される脆弱性レベル。カンマで区切ります。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>asap: 高</description></item>
                /// <item><description>later: 中間</description></item>
                /// <item><description>nntf: 低</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>asap,nntf</para>
                /// </summary>
                [NameInMap("vul_level")]
                [Validation(Required=false)]
                public string VulLevel { get; set; }

            }

            /// <summary>
            /// <para>ノードローテーションを有効にするかどうかを指定します。この特徴はインテリジェントマネージドノードプールでのみサポートされており、デフォルトで有効になっています。通常のノードプールではサポートされていません。</para>
            /// </summary>
            [NameInMap("drift_enabled")]
            [Validation(Required=false)]
            public bool? DriftEnabled { get; set; }

            /// <summary>
            /// <para>マネージドノードプールを有効にするかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: マネージドノードプールを有効にします。</description></item>
            /// <item><description>false: マネージドノードプールを有効にしません。その他の関連構成は、enable が true に設定されている場合にのみ効果を発揮します。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enable")]
            [Validation(Required=false)]
            public bool? Enable { get; set; }

            /// <summary>
            /// <para>自動スペックアップの構成。このパラメーターは、enable が true に設定されている場合にのみ効果を発揮します。</para>
            /// </summary>
            [NameInMap("upgrade_config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyManagementUpgradeConfig UpgradeConfig { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyManagementUpgradeConfig : TeaModel {
                /// <summary>
                /// <para>自動スペックアップを有効にするかどうかを指定します。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>true: 自動スペックアップを有効にします。</description></item>
                /// <item><description>false: 自動スペックアップを無効にします。</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("auto_upgrade")]
                [Validation(Required=false)]
                public bool? AutoUpgrade { get; set; }

                /// <summary>
                /// <para>使用不可ノードの最大数。有効な値: 1～1000。</para>
                /// <para>デフォルト値: 1。</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("max_unavailable")]
                [Validation(Required=false)]
                public long? MaxUnavailable { get; set; }

                /// <summary>
                /// <para>追加ノードの数。このパラメーターまたは surge_percentage のいずれかを指定する必要があります。</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("surge")]
                [Validation(Required=false)]
                public long? Surge { get; set; }

                /// <summary>
                /// <para>追加ノードの割合。このパラメーターまたは surge のいずれかを指定する必要があります。追加ノードの数は、追加ノードの割合にノードの総数を乗じて計算されます。たとえば、追加ノードの割合が 50% に設定され、ノードの総数が 6 の場合、生成される追加ノードの数は 3 (50% × 6) になります。</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("surge_percentage")]
                [Validation(Required=false)]
                public long? SurgePercentage { get; set; }

            }

        }

        /// <summary>
        /// <para><b>[非推奨]</b></para>
        /// <para>エッジノードプールで許可されるノードの最大値。</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("max_nodes")]
        [Validation(Required=false)]
        public long? MaxNodes { get; set; }

        /// <summary>
        /// <para>ノードコンポーネントのリスト。</para>
        /// </summary>
        [NameInMap("node_components")]
        [Validation(Required=false)]
        public List<DescribeClusterNodePoolDetailResponseBodyNodeComponents> NodeComponents { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyNodeComponents : TeaModel {
            /// <summary>
            /// <para>ノードコンポーネントの構成。</para>
            /// </summary>
            [NameInMap("config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyNodeComponentsConfig Config { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyNodeComponentsConfig : TeaModel {
                /// <summary>
                /// <para>ノードコンポーネントのカスタム構成。</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;cpuManagerPolicy&quot;:&quot;static&quot;}</para>
                /// </summary>
                [NameInMap("custom_config")]
                [Validation(Required=false)]
                public Dictionary<string, object> CustomConfig { get; set; }

                /// <summary>
                /// <para>ノードコンポーネントの環境変数。</para>
                /// </summary>
                [NameInMap("envs")]
                [Validation(Required=false)]
                public List<DescribeClusterNodePoolDetailResponseBodyNodeComponentsConfigEnvs> Envs { get; set; }
                public class DescribeClusterNodePoolDetailResponseBodyNodeComponentsConfigEnvs : TeaModel {
                    /// <summary>
                    /// <para>環境変数の名前。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LOG_LEVEL</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>環境変数の値。</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>info</para>
                    /// </summary>
                    [NameInMap("value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

            }

            /// <summary>
            /// <para>ノードコンポーネントのカスタム構成のバージョン番号。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("config_revision")]
            [Validation(Required=false)]
            public string ConfigRevision { get; set; }

            /// <summary>
            /// <para>ノードコンポーネントの名前。</para>
            /// 
            /// <b>Example:</b>
            /// <para>kubelet</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>ノードコンポーネントのバージョン。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.33.3-aliyun.1</para>
            /// </summary>
            [NameInMap("version")]
            [Validation(Required=false)]
            public string Version { get; set; }

        }

        /// <summary>
        /// <para>ノード構成。</para>
        /// </summary>
        [NameInMap("node_config")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyNodeConfig NodeConfig { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyNodeConfig : TeaModel {
            /// <summary>
            /// <para>Kubelet のパラメータ設定。</para>
            /// </summary>
            [NameInMap("kubelet_configuration")]
            [Validation(Required=false)]
            public KubeletConfig KubeletConfiguration { get; set; }

            /// <summary>
            /// <para>ノードのオペレーティングシステム構成。</para>
            /// </summary>
            [NameInMap("node_os_config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyNodeConfigNodeOsConfig NodeOsConfig { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyNodeConfigNodeOsConfig : TeaModel {
                /// <summary>
                /// <para>Hugepage 構成。</para>
                /// </summary>
                [NameInMap("hugepage")]
                [Validation(Required=false)]
                public Hugepage Hugepage { get; set; }

                /// <summary>
                /// <para>sysctl カーネルパラメーター設定。</para>
                /// </summary>
                [NameInMap("sysctl")]
                [Validation(Required=false)]
                public Dictionary<string, object> Sysctl { get; set; }

            }

        }

        /// <summary>
        /// <para>ノードプールの構成。</para>
        /// </summary>
        [NameInMap("nodepool_info")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyNodepoolInfo NodepoolInfo { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyNodepoolInfo : TeaModel {
            /// <summary>
            /// <para>ノードプールが作成された時間。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-04-10T14:25:37.285530433+08:00</para>
            /// </summary>
            [NameInMap("created")]
            [Validation(Required=false)]
            public string Created { get; set; }

            /// <summary>
            /// <para>ノードプールがデフォルトノードプールであるかどうかを示します。通常、クラスターにはデフォルトノードプールが 1 つだけ存在します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><c>true</c>: ノードプールはデフォルトノードプールです。</description></item>
            /// <item><description><c>false</c>: ノードプールはデフォルトノードプールではありません。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("is_default")]
            [Validation(Required=false)]
            public bool? IsDefault { get; set; }

            /// <summary>
            /// <para>ノードプールの名前。</para>
            /// 
            /// <b>Example:</b>
            /// <para>default-nodepool</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>ノードプールの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>np615c0e0966124216a0412e10afe0****</para>
            /// </summary>
            [NameInMap("nodepool_id")]
            [Validation(Required=false)]
            public string NodepoolId { get; set; }

            /// <summary>
            /// <para>リージョン ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("region_id")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>リソースグループの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfmyvw3wjmb****</para>
            /// </summary>
            [NameInMap("resource_group_id")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>ノードプールのタイプ。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><c>ess</c>: 標準ノードプール。マネージドおよび弾力的スケーリングの特徴が含まれます。</description></item>
            /// <item><description><c>edge</c>: エッジノードプール。</description></item>
            /// <item><description><c>lingjun</c>: Lingjun ノードプール。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ess</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>ノードプールが更新された時間。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-04-15T15:39:45.41+08:00</para>
            /// </summary>
            [NameInMap("updated")]
            [Validation(Required=false)]
            public string Updated { get; set; }

        }

        /// <summary>
        /// <para>ノードプールのスケーリンググループ構成。</para>
        /// </summary>
        [NameInMap("scaling_group")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyScalingGroup ScalingGroup { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyScalingGroup : TeaModel {
            /// <summary>
            /// <para>ノードの自動更新を有効にするかどうかを指定します。このパラメーターは、instance_charge_type が PrePaid に設定されている場合にのみ効果を発揮します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: 自動更新を有効にします。</description></item>
            /// <item><description>false: 自動更新を無効にします。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("auto_renew")]
            [Validation(Required=false)]
            public bool? AutoRenew { get; set; }

            /// <summary>
            /// <para>自動更新期間。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>PeriodUnit が Week に設定されている場合、有効な値は 1、2、3 です。</description></item>
            /// <item><description>PeriodUnit が Month に設定されている場合、有効な値は 1、2、3、6、12、24、36、48、60 です。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("auto_renew_period")]
            [Validation(Required=false)]
            public long? AutoRenewPeriod { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[非推奨]</b> 代わりに security_hardening_os パラメーターを使用してください。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("cis_enabled")]
            [Validation(Required=false)]
            [Obsolete]
            public bool? CisEnabled { get; set; }

            /// <summary>
            /// <para>multi_az_policy が COST_OPTIMIZED にセットされている場合に、価格または在庫の制約により十分なスポットインスタンスを作成できない場合、必須の ECS インスタンス数を満たすために従量課金インスタンスを自動的に作成するかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: 必須の ECS インスタンス数を満たすために、システムが従量課金インスタンスを自動的に作成することを許可します。</description></item>
            /// <item><description>false: 必須の ECS インスタンス数を満たすために、システムが従量課金インスタンスを自動的に作成することを許可しません。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("compensate_with_on_demand")]
            [Validation(Required=false)]
            public bool? CompensateWithOnDemand { get; set; }

            /// <summary>
            /// <para>CPU 関連の構成オプション。</para>
            /// </summary>
            [NameInMap("cpu_options")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyScalingGroupCpuOptions CpuOptions { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyScalingGroupCpuOptions : TeaModel {
                /// <summary>
                /// <para>入れ子になった仮想化を有効にするかどうかを指定します。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>disabled: 入れ子になった仮想化を無効にします。</description></item>
                /// <item><description>enabled: 入れ子になった仮想化を有効にします。</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>enabled</para>
                /// </summary>
                [NameInMap("nested_virtualization")]
                [Validation(Required=false)]
                public string NestedVirtualization { get; set; }

            }

            /// <summary>
            /// <para>ノードのデータディスクのカテゴリやサイズなどの構成の組み合わせ。</para>
            /// </summary>
            [NameInMap("data_disks")]
            [Validation(Required=false)]
            public List<DataDisk> DataDisks { get; set; }

            /// <summary>
            /// <para>デプロイメントセットの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds-bp1d19mmbsv3jf6xxxxx</para>
            /// </summary>
            [NameInMap("deploymentset_id")]
            [Validation(Required=false)]
            public string DeploymentsetId { get; set; }

            /// <summary>
            /// <para>ノードプール内の予想ノード数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("desired_size")]
            [Validation(Required=false)]
            public long? DesiredSize { get; set; }

            /// <summary>
            /// <para>ブロックデバイスの初期化構成。</para>
            /// </summary>
            [NameInMap("disk_init")]
            [Validation(Required=false)]
            public List<DiskInit> DiskInit { get; set; }

            /// <summary>
            /// <para>高密度クラウドディスクモードを有効にするかどうかを指定します。このモードは、ノードプールが特定のインスタンスタイプを使用している場合にのみサポートされます。このモードを有効にすると、システムディスクとデータディスクの合計数は、インスタンスタイプでサポートされる高密度クラウドディスクの最大値を超えません。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("enable_high_density_mode")]
            [Validation(Required=false)]
            public bool? EnableHighDensityMode { get; set; }

            /// <summary>
            /// <para>カスタムイメージの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>aliyun_3_x64_20G_alibase_20241218.vhd</para>
            /// </summary>
            [NameInMap("image_id")]
            [Validation(Required=false)]
            public string ImageId { get; set; }

            /// <summary>
            /// <para>オペレーティングシステムイメージのタイプ。このフィールドを使用してノードのオペレーティングシステムを指定することを推奨します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>AliyunLinux: Alinux2 イメージ</description></item>
            /// <item><description>AliyunLinuxSecurity: Alinux2 UEFI イメージ</description></item>
            /// <item><description>AliyunLinux3: Alinux3 イメージ</description></item>
            /// <item><description>AliyunLinux3Arm64: Alinux3 ARM イメージ</description></item>
            /// <item><description>AliyunLinux3Security: Alinux3 UEFI イメージ</description></item>
            /// <item><description>CentOS: CentOS イメージ</description></item>
            /// <item><description>Windows: Windows イメージ</description></item>
            /// <item><description>WindowsCore: Windows Core イメージ</description></item>
            /// <item><description>ContainerOS: コンテナ最適化イメージ</description></item>
            /// <item><description>AliyunLinux3ContainerOptimized: Alinux3 コンテナ最適化イメージ</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AliyunLinux3</para>
            /// </summary>
            [NameInMap("image_type")]
            [Validation(Required=false)]
            public string ImageType { get; set; }

            /// <summary>
            /// <para>ノードプール内のノードの課金方法。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>PrePaid: サブスクリプション</description></item>
            /// <item><description>PostPaid: 従量課金</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PostPaid</para>
            /// </summary>
            [NameInMap("instance_charge_type")]
            [Validation(Required=false)]
            public string InstanceChargeType { get; set; }

            /// <summary>
            /// <para>Elastic Compute Service (ECS) インスタンスのメタデータアクセス構成。</para>
            /// </summary>
            [NameInMap("instance_metadata_options")]
            [Validation(Required=false)]
            public InstanceMetadataOptions InstanceMetadataOptions { get; set; }

            /// <summary>
            /// <para>インスタンスプロパティの構成。</para>
            /// </summary>
            [NameInMap("instance_patterns")]
            [Validation(Required=false)]
            public List<InstancePatterns> InstancePatterns { get; set; }

            /// <summary>
            /// <para>ノードのインスタンスタイプのリスト。</para>
            /// </summary>
            [NameInMap("instance_types")]
            [Validation(Required=false)]
            public List<string> InstanceTypes { get; set; }

            /// <summary>
            /// <para>ノードのパブリック IP アドレスの課金方法。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>PayByBandwidth: 帯域幅課金。</description></item>
            /// <item><description>PayByTraffic: データ転送量課金。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PayByBandwidth</para>
            /// </summary>
            [NameInMap("internet_charge_type")]
            [Validation(Required=false)]
            public string InternetChargeType { get; set; }

            /// <summary>
            /// <para>パブリック IP アドレスのアウトバウンド帯域幅の最大値。単位: Mbit/s。有効な値: 1 ~ 100。</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("internet_max_bandwidth_out")]
            [Validation(Required=false)]
            public long? InternetMaxBandwidthOut { get; set; }

            /// <summary>
            /// <para>キーペアの名前。このパラメーターまたは login_password のいずれかを指定する必要があります。ノードプールがマネージドノードプールである場合、key_pair のみがサポートされます。</para>
            /// 
            /// <b>Example:</b>
            /// <para>pro-nodepool</para>
            /// </summary>
            [NameInMap("key_pair")]
            [Validation(Required=false)]
            public string KeyPair { get; set; }

            /// <summary>
            /// <para>作成された ECS インスタンスに非ルートユーザーとしてログインするかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: 非ルートユーザー (ecs-user) としてログインします。</description></item>
            /// <item><description>false: ルートユーザーとしてログインします。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("login_as_non_root")]
            [Validation(Required=false)]
            public bool? LoginAsNonRoot { get; set; }

            /// <summary>
            /// <para>SSH ログインパスワード。このパラメーターまたは key_pair のいずれかを指定する必要があります。パスワードは 8 ~ 30 文字の長さで、大文字、小文字、数字、特殊文字のうち少なくとも 3 種類を含む必要があります。セキュリティ上の理由から、クエリ結果ではパスワードを暗号化します。</para>
            /// 
            /// <b>Example:</b>
            /// <hr>
            /// </summary>
            [NameInMap("login_password")]
            [Validation(Required=false)]
            public string LoginPassword { get; set; }

            /// <summary>
            /// <para>マルチゾーンスケーリンググループ内の ECS インスタンスのスケーリングポリシー。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><para>PRIORITY: 指定した vSwitch (VSwitchIds.N) に基づいて ECS インスタンスをスケーリングします。最も優先度の高い vSwitch が存在するアクティブなゾーンで ECS インスタンスを作成できない場合、システムは自動的に次に優先度の高い vSwitch を使用して ECS インスタンスを作成します。</para>
            /// </description></item>
            /// <item><description><para>COST_OPTIMIZED: vCPU の単位価格の昇順で ECS インスタンスを作成します。スケーリング設定で複数のインスタンスタイプが指定されており、課金方法にスポットインスタンスが含まれている場合、システムは優先的にスポットインスタンスを作成します。CompensateWithOnDemand パラメーターを使用して、在庫不足によりスポットインスタンスを作成できない場合に、従量課金インスタンスを自動的に作成するかどうかを指定できます。</para>
            /// <remarks>
            /// <para>COST_OPTIMIZED は、スケーリング設定で複数のインスタンスタイプが指定されているか、スポットインスタンスが使用されている場合にのみ効果を発揮します。</para>
            /// </remarks>
            /// </description></item>
            /// <item><description><para>BALANCE: システムは、スケーリンググループで指定されたゾーン全体に ECS インスタンスを均等に割り当てるよう構成されます。在庫不足によりインスタンスがゾーン間に不均等に分散されている場合は、RebalanceInstances 操作を呼び出してリソースのバランスを調整できます。詳細については、「<a href="https://help.aliyun.com/document_detail/71516.html">RebalanceInstances</a>」を参照してください。</para>
            /// </description></item>
            /// </list>
            /// <para>デフォルト値: PRIORITY。</para>
            /// 
            /// <b>Example:</b>
            /// <para>BALANCE</para>
            /// </summary>
            [NameInMap("multi_az_policy")]
            [Validation(Required=false)]
            public string MultiAzPolicy { get; set; }

            /// <summary>
            /// <para>スケーリンググループで必須の従量課金インスタンスの最小値。有効な値: 0 ~ 1000。従量課金インスタンスの数がこの値未満の場合、システムは優先的に従量課金インスタンスを作成します。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("on_demand_base_capacity")]
            [Validation(Required=false)]
            public long? OnDemandBaseCapacity { get; set; }

            /// <summary>
            /// <para>スケーリンググループが従量課金インスタンスの最小値 (on_demand_base_capacity) を満たした後の超過インスタンスにおける従量課金インスタンスの割合。有効な値: 0 ~ 100。</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("on_demand_percentage_above_base_capacity")]
            [Validation(Required=false)]
            public long? OnDemandPercentageAboveBaseCapacity { get; set; }

            /// <summary>
            /// <para>ノードのサブスクリプション期間。このパラメーターは必須であり、instance_charge_type が PrePaid に設定されている場合にのみ効果を発揮します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>period_unit が Week に設定されている場合、有効な値は 1、2、3、4 です。</description></item>
            /// <item><description>period_unit が Month に設定されている場合、有効な値は 1、2、3、4、5、6、7、8、9、12、24、36、48、60 です。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("period")]
            [Validation(Required=false)]
            public long? Period { get; set; }

            /// <summary>
            /// <para>ノードの課金エポック。instance_charge_type が PrePaid に設定されている場合は、エポックを指定する必要があります。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>Month: 月。</description></item>
            /// <item><description>Week: 計算ユニット (CU) としての週。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Month</para>
            /// </summary>
            [NameInMap("period_unit")]
            [Validation(Required=false)]
            public string PeriodUnit { get; set; }

            /// <summary>
            /// <para>オペレーティングシステムのディストリビューション。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>CentOS</description></item>
            /// <item><description>AliyunLinux</description></item>
            /// <item><description>Windows</description></item>
            /// <item><description>WindowsCore</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AliyunLinux</para>
            /// </summary>
            [NameInMap("platform")]
            [Validation(Required=false)]
            public string Platform { get; set; }

            /// <summary>
            /// <para>ノードプールの非公開プール構成。</para>
            /// </summary>
            [NameInMap("private_pool_options")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyScalingGroupPrivatePoolOptions PrivatePoolOptions { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyScalingGroupPrivatePoolOptions : TeaModel {
                /// <summary>
                /// <para>ノードプールの非公開プールの ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>eap-bp67acfmxazb4****</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>ノードプールの非公開プールのタイプ。このパラメーターは、インスタンス起動時の非公開プール容量の一致条件を指定します。エラスティシティ保証または容量予約が効果を発揮すると、インスタンスを起動するための非公開プールが生成されます。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>Open: オープンモード。システムは自動的にオープンの非公開プールの容量に一致させます。条件を満たす非公開プール容量がない場合、システムはパブリックプールリソースを使用してインスタンスを起動します。このモードでは、PrivatePoolOptions.Id パラメーターを指定する必要はありません。</description></item>
                /// <item><description>Target: 指定モード。システムは指定された非公開プールの容量を使用してインスタンスを起動します。指定された非公開プール容量が利用できない場合、インスタンスの起動は失敗します。このモードでは、非公開プール ID を指定する必要があるため、PrivatePoolOptions.Id パラメーターが必須です。</description></item>
                /// <item><description>None: 非公開プールなし。システムは非公開プール容量を使用してインスタンスを起動しません。</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Open</para>
                /// </summary>
                [NameInMap("match_criteria")]
                [Validation(Required=false)]
                public string MatchCriteria { get; set; }

            }

            /// <summary>
            /// <para><b>[非推奨]</b> 代わりに RAM ロール名 (ram_role_name) を使用します。</para>
            /// 
            /// <b>Example:</b>
            /// <para>KubernetesWorkerRole-021dc54f-929b-437a-8ae0-34c24d3e****</para>
            /// </summary>
            [NameInMap("ram_policy")]
            [Validation(Required=false)]
            public string RamPolicy { get; set; }

            /// <summary>
            /// <para>ワーカー RAM ロールの名前。</para>
            /// 
            /// <b>Example:</b>
            /// <para>KubernetesWorkerRole-4a4fa089-80c1-48a5-b3c6-9349311f****</para>
            /// </summary>
            [NameInMap("ram_role_name")]
            [Validation(Required=false)]
            public string RamRoleName { get; set; }

            /// <summary>
            /// <para>ApsaraDB RDS インスタンスを指定すると、クラスター内の ECS インスタンスが自動的に ApsaraDB RDS インスタンスのホワイトリストに追加されます。</para>
            /// </summary>
            [NameInMap("rds_instances")]
            [Validation(Required=false)]
            public List<string> RdsInstances { get; set; }

            /// <summary>
            /// <para>インスタンス作成時に使用されるリソースプールおよびリソースプールポリシー。</para>
            /// </summary>
            [NameInMap("resource_pool_options")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolDetailResponseBodyScalingGroupResourcePoolOptions ResourcePoolOptions { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyScalingGroupResourcePoolOptions : TeaModel {
                /// <summary>
                /// <para>非公開プール ID のリスト。</para>
                /// </summary>
                [NameInMap("private_pool_ids")]
                [Validation(Required=false)]
                public List<string> PrivatePoolIds { get; set; }

                /// <summary>
                /// <para>インスタンス作成時に使用されるリソースプール戦略。有効な値:</para>
                /// <list type="bullet">
                /// <item><description>PrivatePoolFirst: 非公開プールが優先されます。</description></item>
                /// <item><description>PrivatePoolOnly: 非公開プールのみが使用されます。</description></item>
                /// <item><description>None: リソースプール戦略は使用されません。</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PrivatePoolFirst</para>
                /// </summary>
                [NameInMap("strategy")]
                [Validation(Required=false)]
                public string Strategy { get; set; }

            }

            /// <summary>
            /// <para>スケーリンググループの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>asg-2zeieod8giqmov7z****</para>
            /// </summary>
            [NameInMap("scaling_group_id")]
            [Validation(Required=false)]
            public string ScalingGroupId { get; set; }

            /// <summary>
            /// <para>スケーリンググループのスケーリングモード。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>release: 標準モード。スケーリンググループは、リクエストされたリソースに基づいて ECS インスタンスを作成およびリリースすることでインスタンスをスケーリングします。</description></item>
            /// <item><description>recycle: 高速モード。スケーリンググループは、ECS インスタンスの作成、停止、起動を行うことでインスタンスをスケーリングし、後続のスケーリング操作を高速化します。インスタンスが停止されている場合、コンピューティングリソースに対しては課金されませんが、ローカルディスクを持つインスタンスを除き、ストレージリソースに対しては引き続き課金されます。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>release</para>
            /// </summary>
            [NameInMap("scaling_policy")]
            [Validation(Required=false)]
            public string ScalingPolicy { get; set; }

            /// <summary>
            /// <para>ノードプールのセキュリティグループ ID。ノードプールが複数のセキュリティグループに関連付けられている場合、この値は security_group_ids の最初の ID です。</para>
            /// 
            /// <b>Example:</b>
            /// <para>sg-2ze60ockeekspl3d****</para>
            /// </summary>
            [NameInMap("security_group_id")]
            [Validation(Required=false)]
            public string SecurityGroupId { get; set; }

            /// <summary>
            /// <para>ノードプールのセキュリティグループ ID のリスト。</para>
            /// </summary>
            [NameInMap("security_group_ids")]
            [Validation(Required=false)]
            public List<string> SecurityGroupIds { get; set; }

            /// <summary>
            /// <para>Alibaba Cloud OS セキュリティ強化を有効にするかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: Alibaba Cloud OS セキュリティ強化を有効にします。</description></item>
            /// <item><description>false: Alibaba Cloud OS セキュリティ強化を無効にします。
            /// デフォルト値: false。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("security_hardening_os")]
            [Validation(Required=false)]
            public bool? SecurityHardeningOs { get; set; }

            /// <summary>
            /// <para>MLPS 2.0 セキュリティ強化を有効にするかどうかを指定します。この特徴は、システムイメージが Alibaba Cloud Linux 2 または Alibaba Cloud Linux 3 の場合にのみノードに対して有効にできます。Alibaba Cloud は、MLPS 2.0 Level 3 エディションの Alibaba Cloud Linux 2 および Alibaba Cloud Linux 3 イメージに対して、等級保護コンプライアンスベースラインチェック標準およびスキャンプログラムを提供しています。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("soc_enabled")]
            [Validation(Required=false)]
            public bool? SocEnabled { get; set; }

            /// <summary>
            /// <para>使用可能なインスタンスタイプの数。スケーリンググループは、最も費用対効果の高いインスタンスタイプに基づいてスポットインスタンスを均等に作成します。有効な値: 1 ~ 10。</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("spot_instance_pools")]
            [Validation(Required=false)]
            public long? SpotInstancePools { get; set; }

            /// <summary>
            /// <para>スポットインスタンスの補充を有効にするかどうかを指定します。この特徴を有効にすると、スポットインスタンスが回収されるというシステムメッセージをスケーリンググループが受信した際に、回収されるスポットインスタンスを置き換える新しいインスタンスの作成を試みます。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: スポットインスタンスの補充を有効にします。</description></item>
            /// <item><description>false: スポットインスタンスの補充を無効にします。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("spot_instance_remedy")]
            [Validation(Required=false)]
            public bool? SpotInstanceRemedy { get; set; }

            /// <summary>
            /// <para>スポットインスタンスの市場価格範囲の構成。</para>
            /// </summary>
            [NameInMap("spot_price_limit")]
            [Validation(Required=false)]
            public List<DescribeClusterNodePoolDetailResponseBodyScalingGroupSpotPriceLimit> SpotPriceLimit { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyScalingGroupSpotPriceLimit : TeaModel {
                /// <summary>
                /// <para>スポットインスタンスのインスタンスタイプ。</para>
                /// 
                /// <b>Example:</b>
                /// <para>ecs.c6.large</para>
                /// </summary>
                [NameInMap("instance_type")]
                [Validation(Required=false)]
                public string InstanceType { get; set; }

                /// <summary>
                /// <para>インスタンスあたりの市場価格。</para>
                /// <para>&lt;props=&quot;china&quot;&gt;単位: CNY/時間。</para>
                /// <para>&lt;props=&quot;intl&quot;&gt;単位: USD/時間。</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.39</para>
                /// </summary>
                [NameInMap("price_limit")]
                [Validation(Required=false)]
                public string PriceLimit { get; set; }

            }

            /// <summary>
            /// <para>スポットインスタンスの入札戦略。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>NoSpot: 非スポットインスタンス</description></item>
            /// <item><description>SpotWithPriceLimit: スポットインスタンスの最大値価格を設定します</description></item>
            /// <item><description>SpotAsPriceGo: 実際の市場価格に従うシステムの自動入札戦略を使用します</description></item>
            /// </list>
            /// <para>詳細については、「<a href="https://help.aliyun.com/document_detail/157759.html">スポットインスタンス</a>」を参照してください。</para>
            /// 
            /// <b>Example:</b>
            /// <para>NoSpot</para>
            /// </summary>
            [NameInMap("spot_strategy")]
            [Validation(Required=false)]
            public string SpotStrategy { get; set; }

            /// <summary>
            /// <para>システムディスクのバースト機能を有効にするかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: バースト機能を有効にします。この特徴を有効にすると、ワークロードでデータの読み取りおよび書き込みリクエストが急増した場合、クラウドディスクはワークロードが安定するまで、実際のワークロード条件に基づいて一時的にパフォーマンスを向上させます。</description></item>
            /// <item><description>false: バースト機能を無効にします。
            /// このパラメーターは、system_disk_category が cloud_auto にセットされている場合にのみサポートされます。詳細については、「<a href="https://help.aliyun.com/document_detail/368372.html">ESSD AutoPL ディスク</a>」を参照してください。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("system_disk_bursting_enabled")]
            [Validation(Required=false)]
            public bool? SystemDiskBurstingEnabled { get; set; }

            /// <summary>
            /// <para>システムディスクのカテゴリ。優先度の高いディスクカテゴリが利用できない場合、システムは自動的に優先度リスト内の次のディスクカテゴリを使用してシステムディスクを作成します。</para>
            /// </summary>
            [NameInMap("system_disk_categories")]
            [Validation(Required=false)]
            public List<string> SystemDiskCategories { get; set; }

            /// <summary>
            /// <para>ノードのシステムディスクカテゴリ。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>cloud_efficiency: Ultra ディスク。</description></item>
            /// <item><description>cloud_ssd: 標準 SSD。</description></item>
            /// <item><description>cloud_essd: ESSD。</description></item>
            /// <item><description>cloud_auto: ESSD AutoPL。</description></item>
            /// <item><description>cloud_essd_entry: ESSD Entry。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cloud_efficiency</para>
            /// </summary>
            [NameInMap("system_disk_category")]
            [Validation(Required=false)]
            public string SystemDiskCategory { get; set; }

            /// <summary>
            /// <para>システムディスクに使用される暗号化アルゴリズム。有効な値: aes-256。</para>
            /// 
            /// <b>Example:</b>
            /// <para>aes-256</para>
            /// </summary>
            [NameInMap("system_disk_encrypt_algorithm")]
            [Validation(Required=false)]
            public string SystemDiskEncryptAlgorithm { get; set; }

            /// <summary>
            /// <para>システムディスクを暗号化するかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: システムディスクを暗号化します。</description></item>
            /// <item><description>false: システムディスクを暗号化しません。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("system_disk_encrypted")]
            [Validation(Required=false)]
            public bool? SystemDiskEncrypted { get; set; }

            /// <summary>
            /// <para>システムディスクに使用されるキー管理サービス (KMS) キーの ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0e478b7a-4262-4802-b8cb-00d3fb40****</para>
            /// </summary>
            [NameInMap("system_disk_kms_key_id")]
            [Validation(Required=false)]
            public string SystemDiskKmsKeyId { get; set; }

            /// <summary>
            /// <para>システムディスクのパフォーマンスレベル。このパラメーターは ESSD に対してのみ効果を発揮します。パフォーマンスレベルはディスクサイズに関連しています。詳細については、「<a href="https://help.aliyun.com/document_detail/122389.html">ESSD</a>」を参照してください。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>PL0: 中間の同時 I/O パフォーマンスと、比較的安定した読み取り/書き込み待機時間。</description></item>
            /// <item><description>PL1: 中間の同時 I/O パフォーマンスと、比較的安定した読み取り/書き込み待機時間。</description></item>
            /// <item><description>PL2: 高い同時 I/O パフォーマンスと、安定した読み取り/書き込み待機時間。</description></item>
            /// <item><description>PL3: 非常に高い同時 I/O パフォーマンスと、非常に安定した読み取り/書き込み待機時間。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PL1</para>
            /// </summary>
            [NameInMap("system_disk_performance_level")]
            [Validation(Required=false)]
            public string SystemDiskPerformanceLevel { get; set; }

            /// <summary>
            /// <para>システムディスクのプロビジョニング済み読み取りおよび書き込み IOPS。有効な値: 0 ~ min(50,000, 1000 × Capacity - Baseline performance)。Baseline performance = min(1,800 + 50 × Capacity, 50,000)。このパラメーターは、system_disk_category が cloud_auto にセットされている場合にのみサポートされます。詳細については、「<a href="https://help.aliyun.com/document_detail/368372.html">ESSD AutoPL ディスク</a>」を参照してください。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("system_disk_provisioned_iops")]
            [Validation(Required=false)]
            public long? SystemDiskProvisionedIops { get; set; }

            /// <summary>
            /// <para>システムディスクのサイズ。単位: GiB。有効な値: 20 ~ 2048。</para>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("system_disk_size")]
            [Validation(Required=false)]
            public long? SystemDiskSize { get; set; }

            /// <summary>
            /// <para>システムクラウドディスクのスナップショットポリシー。</para>
            /// 
            /// <b>Example:</b>
            /// <para>sp-bp11g8z59rawcud9****</para>
            /// </summary>
            [NameInMap("system_disk_snapshot_policy_id")]
            [Validation(Required=false)]
            public string SystemDiskSnapshotPolicyId { get; set; }

            /// <summary>
            /// <para>ECS インスタンスのタグ。</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<Tag> Tags { get; set; }

            /// <summary>
            /// <para>vSwitch ID のリスト。</para>
            /// </summary>
            [NameInMap("vswitch_ids")]
            [Validation(Required=false)]
            public List<string> VswitchIds { get; set; }

        }

        /// <summary>
        /// <para>ノードプールのステータス。</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyStatus Status { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyStatus : TeaModel {
            /// <summary>
            /// <para>ノードプールの現在の条件。ノードプールのさまざまな次元におけるステータス情報を表します。</para>
            /// </summary>
            [NameInMap("conditions")]
            [Validation(Required=false)]
            public List<DescribeClusterNodePoolDetailResponseBodyStatusConditions> Conditions { get; set; }
            public class DescribeClusterNodePoolDetailResponseBodyStatusConditions : TeaModel {
                /// <summary>
                /// <para>最後のステータストランジションの時間。ISO 8601 フォーマットで、タイムゾーン情報を含みます。</para>
                /// 
                /// <b>Example:</b>
                /// <para>20**-**-30T10:39:00+08:00</para>
                /// </summary>
                [NameInMap("last_transition_time")]
                [Validation(Required=false)]
                public string LastTransitionTime { get; set; }

                /// <summary>
                /// <para>条件の詳細情報。</para>
                /// 
                /// <b>Example:</b>
                /// <para>AutoUpgradeDisabled</para>
                /// </summary>
                [NameInMap("message")]
                [Validation(Required=false)]
                public string Message { get; set; }

                /// <summary>
                /// <para>条件の理由。</para>
                /// 
                /// <b>Example:</b>
                /// <para>UpgradeDisabled</para>
                /// </summary>
                [NameInMap("reason")]
                [Validation(Required=false)]
                public string Reason { get; set; }

                /// <summary>
                /// <para>条件のステータス。</para>
                /// 
                /// <b>Example:</b>
                /// <para>True</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>条件のタイプ。</para>
                /// 
                /// <b>Example:</b>
                /// <para>ImageUpgradeReady</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>失敗したノードの数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("failed_nodes")]
            [Validation(Required=false)]
            public long? FailedNodes { get; set; }

            /// <summary>
            /// <para>正常なノードの数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("healthy_nodes")]
            [Validation(Required=false)]
            public long? HealthyNodes { get; set; }

            /// <summary>
            /// <para>作成中のノードの数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("initial_nodes")]
            [Validation(Required=false)]
            public long? InitialNodes { get; set; }

            /// <summary>
            /// <para>オフラインノードの数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("offline_nodes")]
            [Validation(Required=false)]
            public long? OfflineNodes { get; set; }

            /// <summary>
            /// <para>削除中のノードの数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("removing_nodes")]
            [Validation(Required=false)]
            public long? RemovingNodes { get; set; }

            /// <summary>
            /// <para>作業中のノードの数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("serving_nodes")]
            [Validation(Required=false)]
            public long? ServingNodes { get; set; }

            /// <summary>
            /// <para>ノードプールの状態。有効な値:</para>
            /// <list type="bullet">
            /// <item><description><c>active</c>: ノードプールはアクティブな状態です。</description></item>
            /// <item><description><c>scaling</c>: ノードプールはスケーリング中です。</description></item>
            /// <item><description><c>removing</c>: ノードプールからノードが削除されています。</description></item>
            /// <item><description><c>deleting</c>: ノードプールは削除中です。</description></item>
            /// <item><description><c>updating</c>: ノードプールは更新中です。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>active</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>ノードプール内のノードの総数。</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("total_nodes")]
            [Validation(Required=false)]
            public long? TotalNodes { get; set; }

        }

        /// <summary>
        /// <para>機密コンピューティングクラスターの構成。</para>
        /// </summary>
        [NameInMap("tee_config")]
        [Validation(Required=false)]
        public DescribeClusterNodePoolDetailResponseBodyTeeConfig TeeConfig { get; set; }
        public class DescribeClusterNodePoolDetailResponseBodyTeeConfig : TeaModel {
            /// <summary>
            /// <para>機密コンピューティングクラスターを有効にするかどうかを指定します。有効な値:</para>
            /// <list type="bullet">
            /// <item><description>true: 有効。</description></item>
            /// <item><description>false: 無効。</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("tee_enable")]
            [Validation(Required=false)]
            public bool? TeeEnable { get; set; }

        }

    }

}
