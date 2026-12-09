// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class MigrationJob : TeaModel {
        /// <summary>
        /// <para>currentState</para>
        /// 
        /// <b>Example:</b>
        /// <para>FINAL</para>
        /// </summary>
        [NameInMap("currentState")]
        [Validation(Required=false)]
        public string CurrentState { get; set; }

        /// <summary>
        /// <para>disableSourceClusterAuth</para>
        /// </summary>
        [NameInMap("disableSourceClusterAuth")]
        [Validation(Required=false)]
        public bool? DisableSourceClusterAuth { get; set; }

        /// <summary>
        /// <para>disableTargetClusterAuth</para>
        /// </summary>
        [NameInMap("disableTargetClusterAuth")]
        [Validation(Required=false)]
        public bool? DisableTargetClusterAuth { get; set; }

        /// <summary>
        /// <para>endTime</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767229200000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>migrationJobId</para>
        /// 
        /// <b>Example:</b>
        /// <para>mj-cn-1234567890abc****</para>
        /// </summary>
        [NameInMap("migrationJobId")]
        [Validation(Required=false)]
        public string MigrationJobId { get; set; }

        /// <summary>
        /// <para>phase</para>
        /// 
        /// <b>Example:</b>
        /// <para>FINISH</para>
        /// </summary>
        [NameInMap("phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        /// <summary>
        /// <para>sourceCluster</para>
        /// </summary>
        [NameInMap("sourceCluster")]
        [Validation(Required=false)]
        public MigrationJobSourceCluster SourceCluster { get; set; }
        public class MigrationJobSourceCluster : TeaModel {
            /// <summary>
            /// <para>instanceId</para>
            /// 
            /// <b>Example:</b>
            /// <para>es-cn-1234567890abc****</para>
            /// </summary>
            [NameInMap("instanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>type</para>
            /// 
            /// <b>Example:</b>
            /// <para>CloudInstance</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>startTime</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767225600000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>statusResult</para>
        /// </summary>
        [NameInMap("statusResult")]
        [Validation(Required=false)]
        public List<MigrationJobStatusResult> StatusResult { get; set; }
        public class MigrationJobStatusResult : TeaModel {
            /// <summary>
            /// <para>code</para>
            /// 
            /// <b>Example:</b>
            /// <para>SOURCE_XPACK_CHECK</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>success</para>
            /// </summary>
            [NameInMap("success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

        }

        /// <summary>
        /// <para>targetCluster</para>
        /// </summary>
        [NameInMap("targetCluster")]
        [Validation(Required=false)]
        public MigrationJobTargetCluster TargetCluster { get; set; }
        public class MigrationJobTargetCluster : TeaModel {
            /// <summary>
            /// <para>type</para>
            /// 
            /// <b>Example:</b>
            /// <para>es-cn-2345678901bcd****</para>
            /// </summary>
            [NameInMap("instanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>type</para>
            /// 
            /// <b>Example:</b>
            /// <para>CloudInstance</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>updateTime</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767229200000</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public long? UpdateTime { get; set; }

    }

}
