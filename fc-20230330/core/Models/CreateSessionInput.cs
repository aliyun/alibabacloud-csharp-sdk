// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class CreateSessionInput : TeaModel {
        /// <summary>
        /// <para>Specifies whether to allow the session to access the Internet.</para>
        /// </summary>
        [NameInMap("allowInternetAccess")]
        [Validation(Required=false)]
        public bool? AllowInternetAccess { get; set; }

        /// <summary>
        /// <para>Specifies whether to save only the file system during auto-pause.</para>
        /// </summary>
        [NameInMap("autoPauseFileSystemOnly")]
        [Validation(Required=false)]
        public bool? AutoPauseFileSystemOnly { get; set; }

        /// <summary>
        /// <para>Specifies whether to disable session ID reuse. Default value: false. A value of false indicates that after a session expires, you can continue to send requests with the same session ID. The system treats the request as a new session and binds it to a new instance. A value of true indicates that the session ID cannot be reused after the session expires.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("disableSessionIdReuse")]
        [Validation(Required=false)]
        public bool? DisableSessionIdReuse { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic session pause.</para>
        /// </summary>
        [NameInMap("enableAutoPause")]
        [Validation(Required=false)]
        public bool? EnableAutoPause { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic session resume.</para>
        /// </summary>
        [NameInMap("enableAutoResume")]
        [Validation(Required=false)]
        public bool? EnableAutoResume { get; set; }

        /// <summary>
        /// <para>The JuiceFS mount configuration.</para>
        /// </summary>
        [NameInMap("juiceFsConfig")]
        [Validation(Required=false)]
        public JuiceFsConfig JuiceFsConfig { get; set; }

        /// <summary>
        /// <para>The NAS configuration. If configured, the instance associated with the session can access the specified NAS resources.</para>
        /// </summary>
        [NameInMap("nasConfig")]
        [Validation(Required=false)]
        public NASConfig NasConfig { get; set; }

        /// <summary>
        /// <para>The network configuration used when creating the session.</para>
        /// </summary>
        [NameInMap("network")]
        [Validation(Required=false)]
        public CreateSessionNetworkConfig Network { get; set; }

        /// <summary>
        /// <para>The OSS configuration. If configured, the instance associated with the session can access the specified OSS resources.</para>
        /// </summary>
        [NameInMap("ossMountConfig")]
        [Validation(Required=false)]
        public OSSMountConfig OssMountConfig { get; set; }

        /// <summary>
        /// <para>The deep hibernation retention period, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>86400</para>
        /// </summary>
        [NameInMap("pausedExpirationSeconds")]
        [Validation(Required=false)]
        public long? PausedExpirationSeconds { get; set; }

        /// <summary>
        /// <para>The PolarFS configuration. If configured, the instance associated with the session can access the specified PolarFS resources.</para>
        /// </summary>
        [NameInMap("polarFsConfig")]
        [Validation(Required=false)]
        public PolarFsConfig PolarFsConfig { get; set; }

        /// <summary>
        /// <para>The custom session ID. If you do not specify this parameter, the server generates a session ID. If you specify this parameter, the specified value is used as the session ID. This parameter applies only to the HEADER_FIELD affinity mode. Format requirements: The length is limited to 0 to 64 characters. The first character must be <b>a-zA-Z0-9_</b>, and subsequent characters can be <b>a-zA-Z0-9_-</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom-test-session-id</para>
        /// </summary>
        [NameInMap("sessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>The session idle timeout.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800</para>
        /// </summary>
        [NameInMap("sessionIdleTimeoutInSeconds")]
        [Validation(Required=false)]
        public long? SessionIdleTimeoutInSeconds { get; set; }

        /// <summary>
        /// <para>The session TTL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21600</para>
        /// </summary>
        [NameInMap("sessionTTLInSeconds")]
        [Validation(Required=false)]
        public long? SessionTTLInSeconds { get; set; }

        /// <summary>
        /// <para>The user snapshot retention period, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>604800</para>
        /// </summary>
        [NameInMap("snapshotExpirationSeconds")]
        [Validation(Required=false)]
        public long? SnapshotExpirationSeconds { get; set; }

        /// <summary>
        /// <para>The snapshot ID, which is generated by the server as a standard UUID string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-446655440000</para>
        /// </summary>
        [NameInMap("snapshotId")]
        [Validation(Required=false)]
        public string SnapshotId { get; set; }

    }

}
