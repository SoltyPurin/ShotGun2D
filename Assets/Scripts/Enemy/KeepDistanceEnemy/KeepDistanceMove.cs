using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MoveState
{
    Approach,  // �߂Â�
    Stop,      // �U��
    Leave      // ���E
}
public class KeepDistanceMove : EnemyMove
{
    private MoveState _initState = MoveState.Approach;
    //�������������A�܂���苗�������܂œ����Ȃ�
    private bool _isKeepDistance = true;
    [Header("�܂������o����܂ł̋���")]
    [SerializeField] private float _reStartDistance = 7;

    [Header("�ǂꂭ�炢�߂Â����痣��邩")]
    [SerializeField] private float _leaveDistance = 3;

    [Header("�ǂꂭ�炢���ꂽ��~�܂邩")]
    [SerializeField] private float _leaveStopDistance = 5;


    private float _stoppingTime = 0.0f; //�~�܂��Ă�Ƃ��ɏe�e�������߁A�~�܂��Ă鎞�Ԃ𑪂�
    [Header("�~�܂��Ă鎞�Ɍ����߂̊Ԋu")]
    [SerializeField] private float _timeUntilNextShot = 2.0f;

    [Header("�e�e�̃I�u�W�F�N�g")]
    [SerializeField] private GameObject _bulletObject = default;

    private SEManager _seManager = default;

    private void Start()
    {
        _playerObject = GameObject.FindWithTag(PLAYERTAGNAME);//�v���C���[�̃I�u�W�F�N�g��T�����đ��

        //�ŏ��Ƀv���C���[�̕������v�Z���Ă݂�
        _direction = (_playerObject.transform.position - transform.position).normalized;

        GameObject seManagerObject = GameObject.FindWithTag("SEManager");
        _seManager = seManagerObject.GetComponent<SEManager>();

    }
    public override void Moving()
    {
        float distance = Vector2.Distance(_playerObject.transform.position, this.transform.position);

        switch (_initState)
        {
            case MoveState.Approach:

                //�v���C���[�̍��W���玩���̍��W���������Ƃŕ������擾
                _direction = (_playerObject.transform.position - transform.position).normalized;
                //�ړ������ɑ��x�Ǝ��Ԃ��|���Ĉړ�������
                transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;

                if (distance <= _keepDistance)
                {
                    _initState = MoveState.Stop;
                }
                break;

            case MoveState.Stop:

                //�~�܂��Ă鎞�Ԃ��v������
                _stoppingTime += Time.fixedDeltaTime;
                //�~�܂��Ă鎞�Ԃ��������l�𒴂�����e������
                if (_stoppingTime >= _timeUntilNextShot)
                {
                    //�e�e�𐶐�����GameObject�^�̕ϐ��ɑ��
                    GameObject bullet = Instantiate(_bulletObject, transform.position, Quaternion.identity);
                    //GameObject�^�̕ϐ�����X�N���v�g���擾����
                    EnemyShotBullet scriptOfBullet = bullet.GetComponent<EnemyShotBullet>();
                    //�v���C���[�̍��W���玩���̍��W���������Ƃŕ������擾
                    _direction = (_playerObject.transform.position - transform.position).normalized;
                    //����������Ă����X�N���v�g��direction�̏���n���ă��\�b�h�����s
                    scriptOfBullet.DirectionSetting(_direction);
                    //�ˌ����Đ�
                    _seManager.PlayEnemyShotSound();
                    //�~�܂��Ă鎞�Ԃ����Z�b�g
                    _stoppingTime = 0.0f;
                }

                //�������ǐՊJ�n�������������Ƃ��ǐՊJ�n
                if (distance > _reStartDistance)
                {
                    _initState = MoveState.Approach;
                }

                //���������E��������������Ƃ��ɗ��E�J�n
                if(distance <= _leaveDistance)
                {
                    _initState = MoveState.Leave;
                }
                    break;

            case MoveState.Leave:

                _direction = (_playerObject.transform.position - transform.position).normalized * -1;
                transform.position += (Vector3)_direction * _moveSpeed * Time.fixedDeltaTime;

                if (distance > _leaveStopDistance)
                {
                    _initState = MoveState.Stop;
                }

                break;
        }
    }
}
//���u�L�����͂�����x�����̑z�����ł�����������
//���u�L������2�̃C���v�b�g�������Ȃ�
//�߂Â��Ă��鎞�������Ƃ��������C���v�b�g�ɂ���
//���u��̂ɑ΂��Ă���Ȃɍl���������
//�y�ɃN���A�ł��鏊�Ƃ��܂������Ȃ��Ȃ鏊����������킯��
//�G�̓����������������p�^�[��������Ă����Ă��������Ă����V�X�e���Ƃ��ł����������H
//�����̎�ނ��������I�ׂ���N���X������Ă���
//�����͑��k
//���u�����܂������Ȃ�
//���Ղ͊w�K������
//�����I�ȃv���C���[�̃��x����z�肵�Ēʂ��̃Q�[�������
//�v���g�^�C�v�͕���Ȃ��ō��B���������x���f�U�C���ɂ͋C��t����
//�������������V��łق������Ă����`����点��
//����Ȃ��ł�������x�L���͈͂ɒʗp����Q�[���f�U�C����


