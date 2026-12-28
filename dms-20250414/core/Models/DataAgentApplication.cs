// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class DataAgentApplication : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>avgwuxxxxxxxxhldt7el9</para>
        /// </summary>
        [NameInMap("AgentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>ac6izw6xxxxxxxxxxx3ulya0d</para>
        /// </summary>
        [NameInMap("AppId")]
        [Validation(Required=false)]
        public string AppId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>test-app-name</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para><a href="https://abc123.app.pre.datapaw-app.cloud">https://abc123.app.pre.datapaw-app.cloud</a></para>
        /// </summary>
        [NameInMap("AppUrl")]
        [Validation(Required=false)]
        public string AppUrl { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("ApplicationExtraInfo")]
        [Validation(Required=false)]
        public string ApplicationExtraInfo { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("ApplicationRevision")]
        [Validation(Required=false)]
        public long? ApplicationRevision { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SCRIPT_EXIT_FAILED</para>
        /// </summary>
        [NameInMap("AvailabilityErrorCode")]
        [Validation(Required=false)]
        public string AvailabilityErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>stage=script, exitCode=2</para>
        /// </summary>
        [NameInMap("AvailabilityErrorMessage")]
        [Validation(Required=false)]
        public string AvailabilityErrorMessage { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>test-name</para>
        /// </summary>
        [NameInMap("CreatorName")]
        [Validation(Required=false)]
        public string CreatorName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>30031588888885853</para>
        /// </summary>
        [NameInMap("CreatorUid")]
        [Validation(Required=false)]
        public string CreatorUid { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>this is a test application</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-09-12T10:40:12.000+00:00</para>
        /// </summary>
        [NameInMap("GmtCreated")]
        [Validation(Required=false)]
        public string GmtCreated { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-09-12T10:40:12.000+00:00</para>
        /// </summary>
        [NameInMap("GmtModified")]
        [Validation(Required=false)]
        public string GmtModified { get; set; }

        [NameInMap("LastRequest")]
        [Validation(Required=false)]
        public DataAgentApplicationLastRequest LastRequest { get; set; }
        public class DataAgentApplicationLastRequest : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>RESTART</para>
            /// </summary>
            [NameInMap("Action")]
            [Validation(Required=false)]
            public string Action { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>SCRIPT_EXIT_FAILED</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>stage=script, exitCode=2</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1673828888852166</para>
        /// </summary>
        [NameInMap("MainUid")]
        [Validation(Required=false)]
        public string MainUid { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>single</para>
        /// </summary>
        [NameInMap("NetworkMode")]
        [Validation(Required=false)]
        public string NetworkMode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ObservationStale")]
        [Validation(Required=false)]
        public bool? ObservationStale { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("PublicAccessEnabled")]
        [Validation(Required=false)]
        public bool? PublicAccessEnabled { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Ready")]
        [Validation(Required=false)]
        public bool? Ready { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>sg-example</para>
        /// </summary>
        [NameInMap("SecurityGroupId")]
        [Validation(Required=false)]
        public string SecurityGroupId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>axc3lsxxxxxxxxxdapwe</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>REGISTERED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>vsw-example</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("VersionNo")]
        [Validation(Required=false)]
        public string VersionNo { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>vpc-example</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>3700inkdc2y7zs0r37m5pika6</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
